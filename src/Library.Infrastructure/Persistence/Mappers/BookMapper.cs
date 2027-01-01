using Library.Domain.Entities;
using Library.Infrastructure.Persistence.Entities;

namespace Library.Infrastructure.Persistence.Mappers;

public static class BookMapper
{
    public static Book ToDomain(this BookEntity bookEntity) =>
        Book.Reconstitute(
            new()
            {
                Id = bookEntity.Id,
                Author = bookEntity.Author,
                IsbnNumber = bookEntity.IsbnNumber,
                Title = bookEntity.Title,
                Description = bookEntity.Description,
                YearOfRelease = bookEntity.YearOfRelease,
                Status = bookEntity.Status,
            }
        );

    public static BookEntity ToPersistence(this Book book) =>
        new()
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            IsbnNumber = book.IsbnNumber.Value,
            Description = book.Description,
            YearOfRelease = book.YearOfRelease?.Value ?? null,
            Status = book.Status,
        };

    public static void UpdateFromDomain(this BookEntity bookEntity, Book book)
    {
        if (bookEntity.Id != book.Id)
            throw new InvalidOperationException("Domain entity does not match persistence entity");

        bookEntity.Title = book.Title;
        bookEntity.Author = book.Author;
        bookEntity.IsbnNumber = book.IsbnNumber.Value;
        bookEntity.Description = book.Description;
        bookEntity.YearOfRelease = book.YearOfRelease?.Value ?? null;
        bookEntity.Status = book.Status;
    }
}
