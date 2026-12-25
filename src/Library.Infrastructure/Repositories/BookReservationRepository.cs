using Library.Application.Abstractions.Persistence;
using Library.Domain.Entities;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookReservationRepository(AppDbContext dbContext, TimeProvider timeProvider)
    : IBookReservationRepository
{
    public async Task<bool> HasUserPendingReservationForBook(
        Guid userId,
        Guid bookId,
        CancellationToken cancellationToken
    ) =>
        await dbContext.BookReservations.AnyAsync(
            reservation =>
                reservation.RequesterId == userId
                && reservation.BookCopy != null
                && reservation.BookCopy.Book != null
                && reservation.BookCopy.Book.Id == bookId
                && reservation.CancelledAt == null
                && (
                    reservation.ExpiresAt == null
                    || reservation.ExpiresAt > timeProvider.GetUtcNow()
                )
                && reservation.FulfilledAt == null,
            cancellationToken
        );

    public void Add(BookReservation bookReservation)
    {
        dbContext.BookReservations.Add(bookReservation.ToPersistence());
    }
}
