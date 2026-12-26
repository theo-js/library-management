using Library.Domain.Entities;
using Library.Infrastructure.Persistence.Entities;

namespace Library.Infrastructure.Persistence.Mappers;

public static class BookReservationMapper
{
    public static BookReservation ToDomain(this BookReservationEntity bookReservationEntity) =>
        BookReservation.Reconstitute(
            new()
            {
                Id = bookReservationEntity.Id,
                BookCopyId = bookReservationEntity.BookCopyId,
                RequestedAt = bookReservationEntity.RequestedAt,
                RequesterId = bookReservationEntity.RequesterId,
                CancelledAt = bookReservationEntity.CancelledAt,
                CancellerId = bookReservationEntity.CancellerId,
                ReadyForPickupAt = bookReservationEntity.ReadyForPickupAt,
                ExpiresAt = bookReservationEntity.ExpiresAt,
                FulfilledAt = bookReservationEntity.FulfilledAt,
            }
        );

    public static BookReservationEntity ToPersistence(this BookReservation bookReservation) =>
        new()
        {
            Id = bookReservation.Id,
            BookCopyId = bookReservation.BookCopyId,
            RequestedAt = bookReservation.RequestedAt,
            RequesterId = bookReservation.RequesterId,
            CancelledAt = bookReservation.CancelledAt,
            CancellerId = bookReservation.CancellerId,
            ReadyForPickupAt = bookReservation.ReadyForPickupAt,
            ExpiresAt = bookReservation.ExpiresAt,
            FulfilledAt = bookReservation.FulfilledAt,
        };

    public static void UpdateFromDomain(
        this BookReservationEntity bookReservationEntity,
        BookReservation bookReservation
    )
    {
        bookReservationEntity.BookCopyId = bookReservation.BookCopyId;
        bookReservationEntity.RequestedAt = bookReservation.RequestedAt;
        bookReservationEntity.RequesterId = bookReservation.RequesterId;
        bookReservationEntity.CancelledAt = bookReservation.CancelledAt;
        bookReservationEntity.CancellerId = bookReservation.CancellerId;
        bookReservationEntity.ReadyForPickupAt = bookReservation.ReadyForPickupAt;
        bookReservationEntity.ExpiresAt = bookReservation.ExpiresAt;
        bookReservationEntity.FulfilledAt = bookReservation.FulfilledAt;
    }
}
