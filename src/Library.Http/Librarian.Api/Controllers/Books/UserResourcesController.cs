using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using Library.Application.Features.Users.Dtos.BookReservationListItem;
using Library.Application.Features.Users.Queries.GetUserBorrowingHistory;
using Library.Application.Features.Users.Queries.GetUserReservationHistory;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Librarian.Api.Controllers.Books;

[Route("users/{userId:Guid}")]
[ApiController]
public class UserResourcesController(ISender sender) : ControllerBase
{
    [HttpGet("borrowings")]
    public async Task<
        ActionResult<PagedResult<BookBorrowingListItemResponse>>
    > GetUserBorrowingHistory(
        Guid userId,
        [FromHeader(Name = "X-Page")] string? page,
        [FromHeader(Name = "X-Page-Size")] string? pageSize,
        [FromQuery(Name = "sort")] GetUserBorrowingQuerySort? sort,
        CancellationToken cancellationToken
    ) =>
        await sender.Send(
            new GetUserBorrowingHistoryQuery(
                userId,
                sort,
                string.IsNullOrEmpty(page) ? null : int.Parse(page),
                string.IsNullOrEmpty(pageSize) ? null : int.Parse(pageSize)
            ),
            cancellationToken
        );

    [HttpGet("reservations")]
    public async Task<
        ActionResult<PagedResult<BookReservationListItemResponse>>
    > GetUserReservationHistory(
        Guid userId,
        [FromHeader(Name = "X-Page")] string? page,
        [FromHeader(Name = "X-Page-Size")] string? pageSize,
        [FromQuery(Name = "sort")] GetUserReservationQuerySort? sort,
        CancellationToken cancellationToken
    ) =>
        await sender.Send(
            new GetUserReservationHistoryQuery(
                userId,
                sort,
                string.IsNullOrEmpty(page) ? null : int.Parse(page),
                string.IsNullOrEmpty(pageSize) ? null : int.Parse(pageSize)
            ),
            cancellationToken
        );
}
