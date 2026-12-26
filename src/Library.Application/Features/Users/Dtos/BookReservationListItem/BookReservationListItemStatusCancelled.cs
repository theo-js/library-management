namespace Library.Application.Features.Users.Dtos.BookReservationListItem;

public sealed record class BookReservationListItemStatusCancelled(
    DateTime CancelledAt,
    Guid CancellerId
) : BookReservationListItemStatus { }
