namespace Library.Application.Features.Users.Dtos.BookReservationListItem;

public sealed record class BookReservationListItemStatusExpired(DateTime ExpiredAt)
    : BookReservationListItemStatus { }
