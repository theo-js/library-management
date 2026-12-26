using Library.Domain.Entities;

namespace Library.Application.Features.Users.Dtos.BookReservationListItem;

public sealed record class BookReservationListItemBorrowing(
    Guid Id,
    DateOnly Start,
    DateOnly End,
    bool IsReturned
)
{
    public static BookReservationListItemBorrowing FromDomain(
        BookBorrowing borrowing,
        DateTime utcNow
    ) =>
        new(
            borrowing.Id,
            borrowing.BorrowingPeriod.Start,
            borrowing.BorrowingPeriod.End,
            borrowing.ReturnedAt.HasValue && borrowing.ReturnedAt <= DateOnly.FromDateTime(utcNow)
        );
}
