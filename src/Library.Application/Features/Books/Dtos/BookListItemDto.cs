using Library.Domain.Entities;

namespace Library.Application.Features.Books.Dtos;

public record class BookListItemDto(Guid Id, string Title, string Author, string IsbnNumber)
{
    public static BookListItemDto From(Book book) =>
        new(Id: book.Id, Title: book.Title, Author: book.Author, IsbnNumber: book.IsbnNumber.Value);
};
