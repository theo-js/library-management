namespace Library.Application.Abstractions.Identity;

public interface ITokenService
{
    Task<AuthTokens> GenerateTokensAsync(
        AuthenticatedUser user,
        CancellationToken cancellationToken
    );

    Task<AuthTokens> RefreshTokensAsync(string refreshToken, CancellationToken cancellationToken);

    Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);

    Task RevokeActiveRefreshTokensForUserAsync(Guid userId, CancellationToken cancellationToken);
}

public sealed record AuthTokens(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAt
);
