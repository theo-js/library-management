using System;
using Library.Application.Abstractions.Persistence;
using Library.Domain.Entities;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookCopyRepository(AppDbContext dbContext, TimeProvider timeProvider)
    : IBookCopyRepository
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

    public async Task<BookCopy?> GetBookFirstAvailableCopy(
        Guid bookId,
        CancellationToken cancellationToken
    )
    {
        var bookCopyEntity = await dbContext
            .BookCopies.Where(copy => copy.BookId == bookId)
            .Where(copy => copy.BorrowingsHistory.All(borrowing => borrowing.ReturnedAt.HasValue)) // N.B. depending on the final use case, we might want to exclude the reserved copies as well
            .FirstOrDefaultAsync(cancellationToken);

        return bookCopyEntity?.ToDomain(null);
    }

    public async Task<BookCopy?> GetBookCopyWithLowestDemandAsync(
        Guid bookId,
        CancellationToken cancellationToken
    )
    {
        var now = timeProvider.GetUtcNow();

        var bookCopyEntity = await dbContext
            .BookCopies.Where(copy => copy.BookId == bookId)
            .OrderBy(copy =>
                // Count active reservations
                copy.ReservationsHistory.Count(reservation =>
                    reservation.CancelledAt == null
                    && (reservation.ExpiresAt == null || reservation.ExpiresAt > now)
                    && reservation.FulfilledAt == null
                )
                // Add current borrowing to the score if any
                + (copy.BorrowingsHistory.Any(borrowing => borrowing.ReturnedAt == null) ? 1 : 0)
            )
            .FirstOrDefaultAsync(cancellationToken);

        return bookCopyEntity?.ToDomain(null);
    }

    public void AddToBook(BookCopy bookCopy, Guid bookId)
    {
        var bookEntity = bookCopy.ToPersistence();
        bookEntity.BookId = bookId;
        dbContext.BookCopies.Add(bookEntity);
    }

    public void Update(BookCopy bookCopy)
    {
        var bookEntity =
            dbContext.BookCopies.Local.FirstOrDefault(trackedBookCopy =>
                trackedBookCopy.Id == bookCopy.Id
            ) ?? throw new InvalidOperationException("BookCopy not tracked");

        bookEntity.UpdateFromDomain(bookCopy);
    }
}
