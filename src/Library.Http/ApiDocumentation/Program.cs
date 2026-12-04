var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = string.Empty;
        options.SwaggerEndpoint("http://localhost:9000/openapi/v1.json", $"Library Catalog API");
        options.SwaggerEndpoint("http://localhost:5167/openapi/v1.json", $"Library Librarian API");
    });
}

app.Run();
