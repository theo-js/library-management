using System.ComponentModel;
using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Models;
using Library.Application.Features.Users.Queries.GetUserReservationHistory;
using Library.Domain.Entities;
using Library.Infrastructure.Extensions;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookReservationRepository(AppDbContext dbContext, TimeProvider timeProvider)
    : IBookReservationRepository
{
    public async Task<
        PagedResult<IBookReservationRepository.ReservationAndBorrowing>
    > GetUserReservationHistoryAsync(
        Guid userId,
        GetUserReservationQuerySort sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        var query = dbContext
            .BookReservations.AsNoTracking()
            .Where(reservation => reservation.RequesterId == userId);

        query = sort switch
        {
            GetUserReservationQuerySort.RequestedAtAsc => query.OrderBy(reservation =>
                reservation.RequestedAt
            ),
            GetUserReservationQuerySort.RequestedAtDesc => query.OrderByDescending(reservation =>
                reservation.RequestedAt
            ),
            _ => throw new InvalidEnumArgumentException(),
        };

        return await query
            .Select(reservationEntity => new IBookReservationRepository.ReservationAndBorrowing(
                reservationEntity.ToDomain(),
                reservationEntity.FulfilledByBorrowing != null
                    ? reservationEntity.FulfilledByBorrowing.ToDomain()
                    : null
            ))
            .ToPagedResultAsync(page, pageSize, cancellationToken);
    }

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

    public async Task<BookReservation?> GetByIdAsync(
        Guid reservationId,
        CancellationToken cancellationToken
    )
    {
        var reservationEntity = await dbContext.BookReservations.FindAsync(
            reservationId,
            cancellationToken
        );
        if (reservationEntity == null)
            return null;
        return reservationEntity.ToDomain();
    }

    public void Add(BookReservation bookReservation)
    {
        dbContext.BookReservations.Add(bookReservation.ToPersistence());
    }

    public void Update(BookReservation bookReservation)
    {
        var reservationEntity =
            dbContext.BookReservations.Local.FirstOrDefault(trackedReservation =>
                trackedReservation.Id == bookReservation.Id
            ) ?? throw new InvalidOperationException("Book reservation not tracked");

        reservationEntity.UpdateFromDomain(bookReservation);
    }
}
