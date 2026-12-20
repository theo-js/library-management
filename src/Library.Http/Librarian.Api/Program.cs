using Library.Application;
using Library.Http.Common;
using Library.Http.Librarian.Api.Authorization;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.AddCommonApiServices(configureAuthorization: options => options.AddRoleBasedPolicies());
builder.Services.AddLibrarianApplication();

var app = builder.Build();
await app.UseCommonApiConfigurationAsync();

app.Run();
