using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Library.Application.Abstractions.Identity;
using Library.Application.Exceptions;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Library.Infrastructure.Identity.Authentication;

public sealed class JwtTokenService(
    AppDbContext dbContext,
    UserManager<UserEntity> userManager,
    IOptions<JwtOptions> jwtOptions,
    TimeProvider timeProvider
) : ITokenService
{
    private readonly JwtOptions _options = jwtOptions.Value;

    private (string Token, DateTime ExpiresAt) GenerateAccessToken(AuthenticatedUser user)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var expiresAt = now.AddMinutes(_options.AccessTokenExpirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        claims.AddRange(
            user.Roles.Select(role => new Claim(ClaimTypes.Role, role.ToPersistence()))
        );

        var key = new SymmetricSecurityKey(Convert.FromBase64String(_options.Secret));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return (tokenString, expiresAt);
    }

    private static string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return WebEncoders.Base64UrlEncode(randomBytes);
    }

    private static string HashRefreshToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hash);
    }

    public async Task RevokeRefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken
    )
    {
        string tokenHash = HashRefreshToken(refreshToken);
        var tokenEntity = await dbContext.RefreshTokens.FirstOrDefaultAsync(
            rt => rt.TokenHash == tokenHash,
            cancellationToken
        );
        if (tokenEntity is null || tokenEntity.RevokedAt is not null)
            return;

        tokenEntity.RevokedAt = timeProvider.GetUtcNow().UtcDateTime;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<AuthTokens> GenerateTokensAsync(
        AuthenticatedUser user,
        CancellationToken cancellationToken
    )
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var accessToken = GenerateAccessToken(user);

        var refreshToken = GenerateRefreshToken();
        await PersistRefreshTokenAsync(user.Id, refreshToken, createdAt: now, cancellationToken);

        return new AuthTokens(accessToken.Token, refreshToken, accessToken.ExpiresAt);
    }

    public async Task<AuthTokens> RefreshTokensAsync(
        string refreshToken,
        CancellationToken cancellationToken
    )
    {
        var tokenHash = HashRefreshToken(refreshToken);

        var storedToken = await dbContext.RefreshTokens.SingleOrDefaultAsync(
            x => x.TokenHash == tokenHash,
            cancellationToken
        );

        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (storedToken is null || storedToken.RevokedAt.HasValue || storedToken.ExpiresAt <= now)
            throw new ForbiddenException("Invalid refresh token.");

        // Get user
        var user = await userManager.FindByIdAsync(storedToken.UserId.ToString());
        if (
            user is null
            // TODO verify email address
            // || !await userManager.IsEmailConfirmedAsync(user)
            || await userManager.IsLockedOutAsync(user)
        )
            throw new ForbiddenException("Invalid refresh token.");

        var roles = (await userManager.GetRolesAsync(user)).Select(
            (r => UserRole.ToApplication(r))
        );
        var authenticatedUser = new AuthenticatedUser(user.Id, user.Email!, [.. roles]);

        var (accessToken, accessTokenExpiresAt) = GenerateAccessToken(authenticatedUser);

        // Revoke old refresh token.
        storedToken.RevokedAt = now;

        // Generate & persist a new refresh token
        var newRefreshToken = GenerateRefreshToken();
        await PersistRefreshTokenAsync(user.Id, newRefreshToken, createdAt: now, cancellationToken);

        return new AuthTokens(accessToken, newRefreshToken, accessTokenExpiresAt);
    }

    private async Task PersistRefreshTokenAsync(
        Guid userId,
        string refreshToken,
        DateTime createdAt,
        CancellationToken cancellationToken
    )
    {
        dbContext.RefreshTokens.Add(
            new RefreshTokenEntity
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TokenHash = HashRefreshToken(refreshToken),
                CreatedAt = createdAt,
                ExpiresAt = createdAt.AddDays(_options.RefreshTokenExpirationDays),
            }
        );

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ForbiddenException("Invalid refresh token.");
        }
    }

    public async Task RevokeActiveRefreshTokensForUserAsync(
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        await dbContext
            .RefreshTokens.Where(rt => rt.UserId == userId && rt.RevokedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(rt => rt.RevokedAt, now),
                cancellationToken
            );
    }
}
