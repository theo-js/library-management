using Library.Application;
using Library.Http.Common;
using Library.Http.Common.Objects.Headers;
using Library.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder
    .Services.AddOpenApi()
    .AddCatalogApplication()
    .AddInfrastructure(builder.Configuration)
    .AddCommonApiServices()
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

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.UseCors();

app.UseHttpsRedirection();

app.Run();
