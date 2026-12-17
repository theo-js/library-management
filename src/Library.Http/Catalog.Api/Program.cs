using Library.Application;
using Library.Http.Common;

var builder = WebApplication.CreateBuilder(args);

builder.AddCommonApiServices();
builder.Services.AddCatalogApplication();

var app = builder.Build();
await app.UseCommonApiConfigurationAsync();

app.Run();
