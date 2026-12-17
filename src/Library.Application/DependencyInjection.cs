using FluentValidation;
using Library.Application.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application;

public static class DependencyInjection
{
    private static IServiceCollection AddCommonApplication(this IServiceCollection services)
    {
        return services
            .AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly)
            .AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

                cfg.AddOpenBehavior(typeof(TrimStringsBehavior<,>));
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
    }

    public static IServiceCollection AddCatalogApplication(this IServiceCollection services)
    {
        return services.AddCommonApplication();
    }

    public static IServiceCollection AddLibrarianApplication(this IServiceCollection services)
    {
        return services.AddCommonApplication();
    }

    public static IServiceCollection AddIdentityApplication(this IServiceCollection services)
    {
        return services.AddCommonApplication();
    }
}
