using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Swagger UI
    app.UseSwaggerUI(options =>
    {
        options.RoutePrefix = "swagger";
        options.SwaggerEndpoint(
            $"{builder.Configuration["ApiBaseUrls:Identity"]}/openapi/v1.json",
            "Library Identity API"
        );
        options.SwaggerEndpoint(
            $"{builder.Configuration["ApiBaseUrls:Catalog"]}/openapi/v1.json",
            "Library Catalog API"
        );
        options.SwaggerEndpoint(
            $"{builder.Configuration["ApiBaseUrls:Librarian"]}/openapi/v1.json",
            "Library Librarian API"
        );
    });

    // Scalar
    app.MapScalarApiReference(
        endpointPrefix: "scalar",
        configureOptions: options =>
        {
            options.AddDocument(
                "Library Identity API",
                routePattern: $"{builder.Configuration["ApiBaseUrls:Identity"]}/openapi/v1.json"
            );
            options.AddDocument(
                "Library Catalog API",
                routePattern: $"{builder.Configuration["ApiBaseUrls:Catalog"]}/openapi/v1.json"
            );
            options.AddDocument(
                "Library Librarian API",
                routePattern: $"{builder.Configuration["ApiBaseUrls:Librarian"]}/openapi/v1.json"
            );
        }
    );
}

app.Run();
