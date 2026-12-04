using Library.Application.Features.Books.Librarian.Dtos.BookCopies;
using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Features.Books.Librarian.Dtos;

public record class BookDetailsLibrarianDto(
    Guid Id,
    string Title,
    string Author,
    string IsbnNumber,
    IReadOnlyCollection<BookCopyDetailsLibrarianDto> Copies,
    BookStatus Status
)
{
    public static BookDetailsLibrarianDto From(Book book, IReadOnlyCollection<BookCopy> copies) =>
        new(
            Id: book.Id,
            Title: book.Title,
            Author: book.Author,
            IsbnNumber: book.IsbnNumber.Value,
            Copies: [.. copies.Select(BookCopyDetailsLibrarianDto.From)],
            Status: book.Status
        );
};
