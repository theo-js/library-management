using Library.Application;
using Library.Http.Common;

var builder = WebApplication.CreateBuilder(args);

builder.AddCommonApiServices();
builder.Services.AddIdentityApplication();

var app = builder.Build();
await app.UseCommonApiConfigurationAsync();

app.Run();
