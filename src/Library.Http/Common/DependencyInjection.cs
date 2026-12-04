using System.Text.Json.Serialization;
using Library.Http.Common.Filters;
using Library.Http.Common.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Http.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddCommonApiServices(this IServiceCollection services)
    {
        services
            .AddScoped<PaginationHeadersFilter>()
            .AddControllers(options =>
            {
                options.Filters.AddService<PaginationHeadersFilter>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        return services;
    }

    public static void UseCommonConfiguration(this WebApplication app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
