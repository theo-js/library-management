using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using MediatR;

namespace Library.Application.Features.Users.Queries.GetUserBorrowingHistory;

public sealed record class GetUserBorrowingHistoryQuery(
    Guid UserId,
    GetUserBorrowingQuerySort? Sort,
    int? Page,
    int? PageSize
) : IRequest<PagedResult<BookBorrowingListItemResponse>> { }
