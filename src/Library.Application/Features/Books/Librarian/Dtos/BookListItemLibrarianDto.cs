using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Features.Books.Librarian.Dtos;

public record class BookListItemLibrarianDto(
    Guid Id,
    string Title,
    string Author,
    string? Description,
    string IsbnNumber,
    BookStatus Status,
    int? YearOfRelease
)
{
    public static BookListItemLibrarianDto From(Book book) =>
        new(
            Id: book.Id,
            Title: book.Title,
            Author: book.Author,
            Description: book.Description,
            IsbnNumber: book.IsbnNumber.Value,
            book.Status,
            YearOfRelease: book.YearOfRelease?.Value ?? null
        );
};
