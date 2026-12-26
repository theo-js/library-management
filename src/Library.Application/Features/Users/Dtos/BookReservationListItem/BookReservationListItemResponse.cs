using System.ComponentModel;
using Library.Domain.Entities;
using Library.Domain.Enums;

namespace Library.Application.Features.Users.Dtos.BookReservationListItem;

public sealed record class BookReservationListItemResponse(
    DateTime RequestedAt,
    Guid RequesterId,
    BookReservationListItemStatus Status
)
{
    public static BookReservationListItemResponse FromDomain(
        BookReservation reservation,
        BookBorrowing? fulfilledByBorrowing,
        DateTime utcNow
    )
    {
        BookReservationListItemStatus status = reservation.GetStatus(utcNow) switch
        {
            BookReservationStatus.Cancelled => new BookReservationListItemStatusCancelled(
                (DateTime)reservation.CancelledAt!,
                (Guid)reservation.CancellerId!
            ),
            BookReservationStatus.Expired => new BookReservationListItemStatusExpired(
                (DateTime)reservation.ExpiresAt!
            ),
            BookReservationStatus.Fulfilled => new BookReservationListItemStatusFulfilled(
                (DateTime)reservation.FulfilledAt!,
                BookReservationListItemBorrowing.FromDomain(fulfilledByBorrowing!, utcNow)
            ),
            BookReservationStatus.ReadyForPickup =>
                new BookReservationListItemStatusReadyForPickup(),
            BookReservationStatus.Pending => new BookReservationListItemStatusPending(),
            _ => throw new InvalidEnumArgumentException(),
        };

        return new(reservation.RequestedAt, reservation.RequesterId, status);
    }
}
