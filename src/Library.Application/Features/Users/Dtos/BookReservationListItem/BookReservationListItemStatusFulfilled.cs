namespace Library.Application.Features.Users.Dtos.BookReservationListItem;

public sealed record class BookReservationListItemStatusFulfilled(
    DateTime FulfilledAt,
    BookReservationListItemBorrowing FulfilledByBorrowing
) : BookReservationListItemStatus { }
