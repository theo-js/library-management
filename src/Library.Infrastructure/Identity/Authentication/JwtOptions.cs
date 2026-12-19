using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure.Identity.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public string Secret { get; set; } = null!;

    public int AccessTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}

public static class JwtOptionsRegistrator
{
    public static IServiceCollection RegisterJwtOptions(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Issuer),
                "JWT Issuer is required."
            )
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.Audience),
                "JWT Audience is required."
            )
            .Validate(
                options =>
                {
                    if (string.IsNullOrWhiteSpace(options.Secret))
                        return false;

                    try
                    {
                        return Convert.FromBase64String(options.Secret).Length >= 32;
                    }
                    catch (FormatException)
                    {
                        return false;
                    }
                },
                "JWT Secret must be a valid Base64 key of at least 32 bytes."
            )
            .Validate(
                options => options.AccessTokenExpirationMinutes > 0,
                "JWT access token expiration must be positive."
            )
            .Validate(
                options => options.RefreshTokenExpirationDays > 0,
                "JWT refresh token expiration must be positive."
            )
            .ValidateOnStart();

        return services;
    }
}
