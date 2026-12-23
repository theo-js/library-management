using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using MediatR;
using Microsoft.IdentityModel.Tokens;

namespace Library.Application.Features.Users.Queries.GetUserBorrowingHistory;

public class GetUserBorrowingHistoryQueryHandler(IBookBorrowingRepository bookBorrowingRepository)
    : IRequestHandler<GetUserBorrowingHistoryQuery, PagedResult<BookBorrowingListItemResponse>>
{
    private const int DEFAULT_PAGE = 1;
    private const int DEFAULT_PAGE_SIZE = 10;

    public async Task<PagedResult<BookBorrowingListItemResponse>> Handle(
        GetUserBorrowingHistoryQuery query,
        CancellationToken cancellationToken
    ) =>
        await bookBorrowingRepository.GetUserBorrowingHistoryAsync(
            query.UserId,
            query.Sort ?? GetUserBorrowingQuerySort.BorrowedAtDesc,
            query.Page ?? DEFAULT_PAGE,
            query.PageSize ?? DEFAULT_PAGE_SIZE,
            cancellationToken
        );
}
