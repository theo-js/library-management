using System.ComponentModel;
using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using Library.Application.Features.Users.Queries.GetUserBorrowingHistory;
using Library.Infrastructure.Extensions;
using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookBorrowingRepository(AppDbContext dbContext) : IBookBorrowingRepository
{
    public async Task<PagedResult<BookBorrowingListItemResponse>> GetUserBorrowingHistoryAsync(
        Guid userId,
        GetUserBorrowingQuerySort sort,
        int page,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        var query = dbContext.BookBorrowings.Where(borrowing => borrowing.BorrowerId == userId);

        query = sort switch
        {
            GetUserBorrowingQuerySort.BorrowedAtAsc => query.OrderBy(borrowing =>
                borrowing.StartedAt
            ),
            GetUserBorrowingQuerySort.BorrowedAtDesc => query.OrderByDescending(borrowing =>
                borrowing.StartedAt
            ),
            _ => throw new InvalidEnumArgumentException(),
        };

        return await query
            .IgnoreQueryFilters() // include softly deleted entities
            .Select(borrowing => new BookBorrowingListItemResponse(
                borrowing.StartedAt,
                borrowing.ReturnedAt,
                borrowing.ExpectedReturnDate,
                new(
                    Id: borrowing.BorrowedBookCopy!.Book!.Id,
                    Title: borrowing.BorrowedBookCopy.Book.Title,
                    IsbnNumber: borrowing.BorrowedBookCopy.Book.IsbnNumber
                ),
                new(
                    borrowing.Borrower!.Id,
                    borrowing.Borrower.FirstName + " " + borrowing.Borrower.LastName,
                    borrowing.Borrower!.Email ?? ""
                ),
                borrowing.CreatedAt,
                new(
                    borrowing.CreatedBy!.Id,
                    borrowing.CreatedBy.FirstName + " " + borrowing.CreatedBy.LastName,
                    borrowing.CreatedBy!.Email ?? ""
                )
            ))
            .ToPagedResultAsync(page, pageSize, cancellationToken);
    }

    public async Task<bool> HasUserPendingBorrowingForBook(
        Guid userId,
        Guid bookId,
        CancellationToken cancellationToken
    ) =>
        await dbContext.BookBorrowings.AnyAsync(
            borrowing =>
                borrowing.BorrowerId == userId
                && borrowing.BorrowedBookCopy != null
                && borrowing.BorrowedBookCopy.Book != null
                && borrowing.BorrowedBookCopy.Book.Id == bookId
                && borrowing.ReturnedAt == null,
            cancellationToken
        );
}
