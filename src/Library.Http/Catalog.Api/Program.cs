using Library.Application;
using Library.Http.Common;
using Library.Http.Common.Objects.Headers;
using Library.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder
    .Services.AddCommonApiServices()
    .AddOpenApi()
    .AddCatalogApplication()
    .AddInfrastructure(builder.Configuration)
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
    });

var app = builder.Build();

app.UseCommonConfiguration();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.UseCors();

app.UseHttpsRedirection();

app.Run();
