using Library.Application.Abstractions.Identity;
using Library.Application.Common.Validation;
using Library.Infrastructure.Identity.Authentication;
using Library.Infrastructure.Identity.BackgroundServices;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure.Identity;

public static class IdentityDependencyInjection
{
    public static IServiceCollection AddIdentityServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .RegisterJwtOptions(configuration)
            .AddIdentityCore<UserEntity>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = IdentityCharacterRules.AllowedCharacters;
            })
            .AddSignInManager()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddHostedService<RefreshTokenCleanupService>();

        services
            .AddScoped<IUserAuthenticator, UserAuthenticator>()
            .AddScoped<ITokenService, JwtTokenService>()
            .AddScoped<IUserAccountService, UserAccountService>()
            .AddScoped<ICurrentUser, CurrentUser>();

        return services;
    }
}
