using Library.Domain.Entities;

namespace Library.Application.Features.Books.Dtos;

public record class BookDetailsDto(
    Guid Id,
    string Title,
    string Author,
    string IsbnNumber,
    bool IsCurrentlyAvailable
)
{
    public static BookDetailsDto From(Book book, bool isCurrentlyAvailable) =>
        new(
            Id: book.Id,
            Title: book.Title,
            Author: book.Author,
            IsbnNumber: book.IsbnNumber.Value,
            isCurrentlyAvailable
        );
};
