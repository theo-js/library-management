using Library.Application.Abstractions.Identity;
using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using Library.Application.Features.Users.Queries.GetUserBorrowingHistory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Catalog.Api.Controllers;

[Route("borrowings")]
[Authorize]
[ApiController]
public class BorrowingsController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<
        ActionResult<PagedResult<BookBorrowingListItemResponse>>
    > GetUserBorrowingHistory(
        [FromHeader(Name = "X-Page")] string? page,
        [FromHeader(Name = "X-Page-Size")] string? pageSize,
        [FromQuery(Name = "sort")] GetUserBorrowingQuerySort? sort,
        CancellationToken cancellationToken
    ) =>
        await sender.Send(
            new GetUserBorrowingHistoryQuery(
                (Guid)currentUser.UserId!,
                sort,
                string.IsNullOrEmpty(page) ? null : int.Parse(page),
                string.IsNullOrEmpty(pageSize) ? null : int.Parse(pageSize)
            ),
            cancellationToken
        );
}
