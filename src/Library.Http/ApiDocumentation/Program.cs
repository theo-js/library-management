using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Swagger UI
    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = string.Empty;
        options.SwaggerEndpoint("http://localhost:9001/openapi/v1.json", "Library Identity API");
        options.SwaggerEndpoint("http://localhost:9000/openapi/v1.json", "Library Catalog API");
        options.SwaggerEndpoint("http://localhost:5167/openapi/v1.json", "Library Librarian API");
    });

    // Scalar
    app.MapScalarApiReference(
        endpointPrefix: "scalar",
        configureOptions: options =>
        {
            options.AddDocument(
                "Library Identity API",
                routePattern: "http://localhost:9001/openapi/v1.json"
            );
            options.AddDocument(
                "Library Catalog API",
                routePattern: "http://localhost:9000/openapi/v1.json"
            );
            options.AddDocument(
                "Library Librarian API",
                routePattern: "http://localhost:5167/openapi/v1.json"
            );
        }
    );
}

app.Run();
