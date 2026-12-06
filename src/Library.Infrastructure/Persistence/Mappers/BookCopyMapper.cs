using Library.Domain.Entities;
using Library.Infrastructure.Persistence.Entities;

namespace Library.Infrastructure.Persistence.Mappers;

public static class BookCopyMapper
{
    public static BookCopy ToDomain(
        this BookCopyEntity bookCopyEntity,
        BookBorrowingEntity? activeBorrowing
    ) =>
        BookCopy.Reconstitute(
            new()
            {
                Id = bookCopyEntity.Id,
                Condition = bookCopyEntity.Condition,
                ActiveBorrowing = activeBorrowing?.ToDomain() ?? null,
            }
        );

    public static BookCopyEntity ToPersistence(this BookCopy bookCopy) =>
        new() { Id = bookCopy.Id, Condition = bookCopy.Condition };

    public static void UpdateFromDomain(this BookCopyEntity bookCopyEntity, BookCopy bookCopy)
    {
        bookCopyEntity.Condition = bookCopy.Condition;
    }
}
