using Library.Domain.Entities;

namespace Library.Application.Abstractions.Persistence;

public interface IBookReservationRepository
{
    Task<bool> HasUserPendingReservationForBook(
        Guid userId,
        Guid bookId,
        CancellationToken cancellationToken
    );

    void Add(BookReservation bookReservation);
}
