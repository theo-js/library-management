using Library.Domain.Entities;

namespace Library.Application.Features.Books.Catalog.Dtos;

public record class BookListItemCatalogDto(
    Guid Id,
    string Title,
    string Author,
    string? Description,
    string IsbnNumber
)
{
    public static BookListItemCatalogDto From(Book book) =>
        new(
            Id: book.Id,
            Title: book.Title,
            Author: book.Author,
            Description: book.Description,
            IsbnNumber: book.IsbnNumber.Value
        );
};
