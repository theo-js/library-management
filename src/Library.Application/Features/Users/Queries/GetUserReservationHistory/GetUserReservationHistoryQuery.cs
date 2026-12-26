using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos.BookReservationListItem;
using MediatR;

namespace Library.Application.Features.Users.Queries.GetUserReservationHistory;

public sealed record class GetUserReservationHistoryQuery(
    Guid UserId,
    GetUserReservationQuerySort? Sort,
    int? Page,
    int? PageSize
) : IRequest<PagedResult<BookReservationListItemResponse>> { }
