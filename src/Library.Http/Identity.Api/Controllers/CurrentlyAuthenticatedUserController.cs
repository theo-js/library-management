using Library.Application.Abstractions.Identity;
using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using Library.Application.Features.Users.Queries.GetUserBorrowingHistory;
using Library.Application.Features.Users.Queries.GetUserById;
using Library.Http.Identity.Api.Dtos.Requests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Identity.Api.Controllers;

[Route("users/me")]
[Authorize]
[ApiController]
public class CurrentlyAuthenticatedUserController(ISender sender, ICurrentUser currentUser)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<UserDetailsResponse>> GetMyUserDetails(
        CancellationToken cancellationToken
    ) => await sender.Send(new GetUserByIdQuery((Guid)currentUser.UserId!), cancellationToken);

    [HttpPut]
    public async Task<ActionResult> EditMyUser(
        [FromBody] EditUserRequest editUserRequest,
        CancellationToken cancellationToken
    )
    {
        await sender.Send(editUserRequest.ToCommand((Guid)currentUser.UserId!), cancellationToken);
        return NoContent();
    }

    [HttpGet("borrowings")]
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
                string.IsNullOrEmpty(page) ? null : int.Parse(page)
            ),
            cancellationToken
        );
}
