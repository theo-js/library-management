using FluentValidation;
using Library.Application.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Application;

public static class DependencyInjection
{
    private static IServiceCollection AddCommonApplication(this IServiceCollection services)
    {
        return services
            .AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly)
            .AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

                cfg.AddOpenBehavior(typeof(TrimStringsBehavior<,>));
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
    }

    public static IServiceCollection AddCatalogApplication(this IServiceCollection services)
    {
        return services
            .AddCommonApplication()
            .AddScoped<Features.Books.Catalog.Queries.SearchBooks.SearchBooksQueryHandler>()
            .AddScoped<Features.Books.Catalog.Queries.GetBookById.GetBookByIdQueryHandler>();
    }

    public static IServiceCollection AddLibrarianApplication(this IServiceCollection services)
    {
        return services
            .AddCommonApplication()
            .AddScoped<Features.Books.Librarian.Queries.SearchBooks.SearchBooksQueryHandler>()
            .AddScoped<Features.Books.Librarian.Queries.GetBookById.GetBookByIdQueryHandler>()
            .AddScoped<Features.Books.Librarian.Commands.AddBook.AddBookCommandHandler>()
            .AddScoped<Features.Books.Librarian.Commands.DeleteBook.DeleteBookCommandHandler>();
    }

    public static IServiceCollection AddIdentityApplication(this IServiceCollection services)
    {
        return services
            .AddCommonApplication()
            .AddScoped<Features.Accounts.Commands.Register.RegisterCommandHandler>();
    }
}
