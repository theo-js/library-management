using Library.Domain.Entities;

namespace Library.Application.Features.Books.Catalog.Dtos;

public record class BookDetailsCatalogDto(
    Guid Id,
    string Title,
    string Author,
    string IsbnNumber,
    bool IsCurrentlyAvailable
)
{
    public static BookDetailsCatalogDto From(Book book, bool isCurrentlyAvailable) =>
        new(
            Id: book.Id,
            Title: book.Title,
            Author: book.Author,
            IsbnNumber: book.IsbnNumber.Value,
            isCurrentlyAvailable
        );
};
