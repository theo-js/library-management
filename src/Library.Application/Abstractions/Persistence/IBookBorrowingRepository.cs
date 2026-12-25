using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using Library.Application.Features.Users.Queries.GetUserBorrowingHistory;

namespace Library.Application.Abstractions.Persistence;

public interface IBookBorrowingRepository
{
    Task<PagedResult<BookBorrowingListItemResponse>> GetUserBorrowingHistoryAsync(
        Guid userId,
        GetUserBorrowingQuerySort sort,
        int Page,
        int PageSize,
        CancellationToken cancellationToken
    );

    Task<bool> HasUserPendingBorrowingForBook(
        Guid userId,
        Guid bookId,
        CancellationToken cancellationToken
    );
}
