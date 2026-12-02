using Library.Domain.Entities;

namespace Library.Application.Features.Books.Librarian.Dtos;

public record class BookListItemLibrarianDto(
    Guid Id,
    string Title,
    string Author,
    string IsbnNumber
)
{
    public static BookListItemLibrarianDto From(Book book) =>
        new(Id: book.Id, Title: book.Title, Author: book.Author, IsbnNumber: book.IsbnNumber.Value);
};
