using System.Text.Json.Serialization;
using Library.Http.Common.Filters;
using Library.Http.Common.Middlewares;
using Library.Http.Common.Objects.Headers;
using Library.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Library.Http.Common;

public static class DependencyInjection
{
    public static void AddCommonApiServices(this WebApplicationBuilder builder)
    {
        builder
            .Services.AddInfrastructure(builder.Configuration)
            .AddCors(options =>
            {
                if (builder.Environment.IsDevelopment())
                {
                    options.AddDefaultPolicy(policy =>
                    {
                        policy.AllowAnyOrigin();
                        policy.AllowAnyHeader();
                        policy.AllowAnyMethod();
                        policy.WithExposedHeaders(PaginationHeaders.All);
                    });
                }
            })
            .AddScoped<PaginationHeadersFilter>()
            .AddControllers(options =>
            {
                options.Filters.AddService<PaginationHeadersFilter>();
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddOpenApi();
        }
    }

    public static void UseCommonApiConfiguration(this WebApplication app)
    {
        app.UseHttpsRedirection();
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.MapControllers();
        app.UseCors();
    }
}
