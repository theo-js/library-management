using System.Text.Json.Serialization;
using Library.Http.Common.Authorization;
using Library.Http.Common.Filters;
using Library.Http.Common.Middlewares;
using Library.Http.Common.Objects.Headers;
using Library.Infrastructure;
using Library.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace Library.Http.Common;

public static class DependencyInjection
{
    public static void AddCommonApiServices(
        this WebApplicationBuilder builder,
        Action<Microsoft.AspNetCore.Authorization.AuthorizationOptions>? configureAuthorization =
            null,
        bool requireAuthorizationByDefault = false
    )
    {
        builder
            .Services.AddInfrastructure(builder.Configuration)
            .AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    // TODO: Set up CORS
                    policy.AllowAnyOrigin();
                    policy.AllowAnyHeader();
                    policy.AllowAnyMethod();
                    policy.WithExposedHeaders(PaginationHeaders.All);
                });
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

        builder.Services.AddOpenApi(options =>
        {
            // Declare JWT Bearer authentication mechanism
            options.AddDocumentTransformer(
                (document, context, cancellationToken) =>
                {
                    document.Components ??= new OpenApiComponents();

                    document.Components.SecuritySchemes ??=
                        new Dictionary<string, IOpenApiSecurityScheme>();

                    document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        Description = "JWT Authorization",
                    };

                    return Task.CompletedTask;
                }
            );

            // Declare auth only for protected endpoints
            options.AddOperationTransformer(
                (operation, context, cancellationToken) =>
                {
                    var metadata = context.Description.ActionDescriptor.EndpointMetadata;
                    var allowsAnonymous = metadata.OfType<IAllowAnonymous>().Any();
                    var hasAuthorize = metadata.OfType<IAuthorizeData>().Any();

                    var requiresAuthorization =
                        !allowsAnonymous && (requireAuthorizationByDefault || hasAuthorize);

                    if (requiresAuthorization)
                    {
                        operation.Security ??= [];

                        operation.Security.Add(
                            new OpenApiSecurityRequirement
                            {
                                [new OpenApiSecuritySchemeReference("Bearer", context.Document)] =
                                [],
                            }
                        );
                    }

                    return Task.CompletedTask;
                }
            );
        });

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

        app.MapOpenApi().AllowAnonymous();

        app.MapControllers();

        await app.Services.SeedUserRolesAsync();
    }
}
