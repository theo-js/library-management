using System.Text.Json.Serialization;

namespace Library.Application.Features.Users.Dtos.BookReservationListItem;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(BookReservationListItemStatusCancelled), "Cancelled")]
[JsonDerivedType(typeof(BookReservationListItemStatusExpired), "Expired")]
[JsonDerivedType(typeof(BookReservationListItemStatusFulfilled), "Fulfilled")]
[JsonDerivedType(typeof(BookReservationListItemStatusPending), "Pending")]
public abstract record class BookReservationListItemStatus { }
