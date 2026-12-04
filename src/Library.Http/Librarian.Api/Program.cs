using Library.Application;
using Library.Http.Common;

var builder = WebApplication.CreateBuilder(args);

builder.AddCommonApiServices();
builder.Services.AddLibrarianApplication();

var app = builder.Build();
app.UseCommonApiConfiguration();

app.Run();
