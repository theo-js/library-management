using Library.Domain.Common;
using Library.Domain.Enums;
using Library.Domain.Exceptions;

namespace Library.Domain.Entities;

public class BookReservation
    : Entity,
        IEntity<
            BookReservation,
            BookReservationProps,
            BookReservationCreationProps,
            BookReservationReconstitutionProps
        >
{
    public DateTime RequestedAt { get; private set; }
    public Guid RequesterId { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public Guid? CancellerId { get; private set; }
    public DateTime? ReadyForPickupAt { get; private set; }
    public DateTime? FulfilledAt { get; private set; }
    public Guid? ResultingBorrowingId { get; private set; }
    public DateTime? ExpiresAt { get; private set; }

    public Guid BookCopyId { get; private set; }

    public void Cancel(Guid cancellerId, DateTime utcNow)
    {
        if (GetStatus(utcNow) == BookReservationStatus.Cancelled)
            throw new BookReservationAlreadyCancelledException();

        CancelledAt = utcNow;
        CancellerId = cancellerId;
    }

    public BookReservationStatus GetStatus(DateTime utcNow)
    {
        if (CancelledAt.HasValue)
            return BookReservationStatus.Cancelled;
        if (ExpiresAt.HasValue && ExpiresAt <= utcNow)
            return BookReservationStatus.Expired;
        if (FulfilledAt.HasValue)
            return BookReservationStatus.Fulfilled;
        if (ReadyForPickupAt.HasValue)
            return BookReservationStatus.ReadyForPickup;
        return BookReservationStatus.Pending;
    }

    private BookReservation(BookReservationProps props)
        : base(props)
    {
        BookCopyId = props.BookCopyId;
        RequesterId = props.RequesterId;
        RequestedAt = props.RequestedAt;
        CancelledAt = props.CancelledAt;
        CancellerId = props.CancellerId;
        ReadyForPickupAt = props.ReadyForPickupAt;
        ExpiresAt = props.ExpiresAt;
        FulfilledAt = props.FulfilledAt;
    }

    public static BookReservation Create(BookReservationCreationProps props) =>
        new(
            new()
            {
                BookCopyId = props.BookCopyId,
                RequesterId = props.RequesterId,
                RequestedAt = DateTime.UtcNow,
                CancelledAt = null,
                CancellerId = null,
                ReadyForPickupAt = null,
                ExpiresAt = null,
                FulfilledAt = null,
            }
        );

    public static BookReservation Reconstitute(BookReservationReconstitutionProps props) =>
        new(props);
}
