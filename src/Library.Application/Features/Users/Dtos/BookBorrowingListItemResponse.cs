namespace Library.Application.Features.Users.Dtos;

public sealed record class BookBorrowingListItemResponse(
    DateOnly StartedAt,
    DateOnly? ReturnedAt,
    DateOnly ExpectedReturnDate,
    BookBorrowingListItemBook Book,
    BookBorrowingListItemUser Borrower,
    DateTime CreatedAt,
    BookBorrowingListItemUser CreatedBy
) { }

public sealed record class BookBorrowingListItemBook(Guid Id, string Title, string IsbnNumber) { }

public sealed record class BookBorrowingListItemUser(Guid Id, string FullName, string Email) { }
