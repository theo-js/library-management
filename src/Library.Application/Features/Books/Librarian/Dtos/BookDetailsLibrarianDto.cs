using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Features.Books.Librarian.Dtos;

public record class BookDetailsLibrarianDto(
    Guid Id,
    string Title,
    string Author,
    string IsbnNumber,
    bool IsCurrentlyAvailable,
    BookStatus Status
)
{
    public static BookDetailsLibrarianDto From(Book book, bool isCurrentlyAvailable) =>
        new(
            Id: book.Id,
            Title: book.Title,
            Author: book.Author,
            IsbnNumber: book.IsbnNumber.Value,
            isCurrentlyAvailable,
            Status: book.Status
        );
};
