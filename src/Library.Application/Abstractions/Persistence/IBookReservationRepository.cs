using Library.Application.Common.Models;
using Library.Application.Features.Users.Queries.GetUserReservationHistory;
using Library.Domain.Entities;

namespace Library.Application.Abstractions.Persistence;

public interface IBookReservationRepository
{
    public sealed record ReservationAndBorrowing(
        BookReservation Reservation,
        BookBorrowing? FulfilledByBorrowing
    );

    Task<PagedResult<ReservationAndBorrowing>> GetUserReservationHistoryAsync(
        Guid userId,
        GetUserReservationQuerySort sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken
    );

    Task<bool> HasUserPendingReservationForBook(
        Guid userId,
        Guid bookId,
        CancellationToken cancellationToken
    );

    Task<BookReservation?> GetByIdAsync(Guid reservationId, CancellationToken cancellationToken);

    void Add(BookReservation bookReservation);
    void Update(BookReservation bookReservation);
}
