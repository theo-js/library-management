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
            new() { Id = bookCopyEntity.Id, ActiveBorrowing = activeBorrowing?.ToDomain() ?? null }
        );

    public static BookCopyEntity ToPersistence(this BookCopy bookCopy) =>
        new() { Id = bookCopy.Id };
}
