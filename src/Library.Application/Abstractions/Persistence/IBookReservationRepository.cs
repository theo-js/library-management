using Library.Domain.Entities;

namespace Library.Application.Abstractions.Persistence;

public interface IBookReservationRepository
{
    Task<bool> HasUserPendingReservationForBook(
        Guid userId,
        Guid bookId,
        CancellationToken cancellationToken
    );

    Task<BookReservation?> GetByIdAsync(Guid reservationId, CancellationToken cancellationToken);

    void Add(BookReservation bookReservation);
    void Update(BookReservation bookReservation);
}
