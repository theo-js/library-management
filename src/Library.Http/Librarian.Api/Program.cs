using Library.Application;
using Library.Http.Common;
using Library.Http.Common.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.AddCommonApiServices(
    configureAuthorization: options =>
    {
        options.FallbackPolicy = options.GetPolicy(ApiAuthorizationPolicies.LibrarianOrAdmin);
        options.DefaultPolicy = options.FallbackPolicy!;
    },
    requireAuthorizationByDefault: true
);
builder.Services.AddLibrarianApplication();

var app = builder.Build();
await app.UseCommonApiConfigurationAsync();

app.Run();
