using System.Text;
using System.Text.Json.Serialization;
using Library.Http.Common.Authorization;
using Library.Http.Common.Filters;
using Library.Http.Common.Middlewares;
using Library.Http.Common.Objects.Headers;
using Library.Infrastructure;
using Library.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;

namespace Library.Http.Common;

public static class DependencyInjection
{
    public static void AddCommonApiServices(
        this WebApplicationBuilder builder,
        Action<Microsoft.AspNetCore.Authorization.AuthorizationOptions>? configureAuthorization =
            null
    )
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

        builder
            .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],

                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["Jwt:Audience"],

                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Convert.FromBase64String(builder.Configuration["Jwt:Secret"]!)
                    ),
                };
            });
        builder.Services.AddAuthorization(options =>
        {
            options.AddRoleBasedPolicies();
            configureAuthorization?.Invoke(options);
        });
    }

    public static async Task UseCommonApiConfigurationAsync(this WebApplication app)
    {
        app.UseHttpsRedirection();

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.UseCors();

        app.UseAuthentication();
        app.UseAuthorization();

        if (app.Environment.IsDevelopment())
            app.MapOpenApi().AllowAnonymous();

        app.MapControllers();

        await app.Services.SeedUserRolesAsync();
    }
}
