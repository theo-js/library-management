using System;
using Library.Application.Abstractions.Persistence;
using Library.Domain.Entities;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookCopyRepository(AppDbContext dbContext) : IBookCopyRepository
{
    public async Task<BookCopy?> GetByIdAsync(Guid bookCopyId, CancellationToken cancellationToken)
    {
        var bookCopyEntity = await dbContext
            .BookCopies.Where((copy) => copy.Id == bookCopyId)
            .Include(
                // W/ active (not returned) borrowing
                (copy) => copy.BorrowingsHistory.Where((borrowing) => borrowing.ReturnedAt == null)
            )
            .FirstOrDefaultAsync(cancellationToken);

        if (bookCopyEntity is null)
            return null;

        var activeBorrowing = bookCopyEntity.BorrowingsHistory.SingleOrDefault();

        return bookCopyEntity.ToDomain(activeBorrowing);
    }

    public async Task<IReadOnlyCollection<BookCopy>> GetByBookIdAsync(
        Guid bookId,
        CancellationToken cancellationToken
    )
    {
        return await dbContext
            .BookCopies.Where((bookCopyEntity) => bookCopyEntity.BookId == bookId)
            .Include(
                // W/ active (not returned) borrowing
                (bookCopyEntity) =>
                    bookCopyEntity.BorrowingsHistory.Where(
                        (borrowing) => borrowing.ReturnedAt == null
                    )
            )
            .Select(
                (bookCopyEntity) =>
                    bookCopyEntity.ToDomain(bookCopyEntity.BorrowingsHistory.SingleOrDefault())
            )
            .ToListAsync(cancellationToken);
    }

    public void AddToBook(BookCopy bookCopy, Guid bookId)
    {
        var bookEntity = bookCopy.ToPersistence();
        bookEntity.BookId = bookId;
        dbContext.BookCopies.Add(bookEntity);
    }

    public void Update(BookCopy bookCopy)
    {
        var bookEntity = dbContext.BookCopies.Local.FirstOrDefault(trackedBookCopy =>
            trackedBookCopy.Id == bookCopy.Id
        );
        if (bookEntity == null)
            throw new InvalidOperationException("BookCopy not tracked");

        bookEntity.UpdateFromDomain(bookCopy);
    }
}
