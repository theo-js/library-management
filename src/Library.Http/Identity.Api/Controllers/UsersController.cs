using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using Library.Application.Features.Users.Queries.GetUserById;
using Library.Application.Features.Users.Queries.SearchUsers;
using Library.Http.Common.Authorization;
using Library.Http.Identity.Api.Dtos.Requests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Identity.Api.Controllers;

[Route("users")]
[ApiController]
public class UsersController(ISender sender) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = ApiAuthorizationPolicies.LibrarianOrAdmin)]
    public async Task<ActionResult<PagedResult<UserListItemResponse>>> GetPagedUsers(
        [FromHeader(Name = "X-Page")] string? page,
        [FromHeader(Name = "X-Page-Size")] string? pageSize,
        [FromQuery(Name = "s")] string? searchTerm,
        [FromQuery(Name = "c")] UserSearchCriteria? searchCriteria,
        CancellationToken cancellationToken
    ) =>
        await sender.Send(
            new SearchUsersQuery(
                string.IsNullOrEmpty(page) ? null : int.Parse(page),
                string.IsNullOrEmpty(pageSize) ? null : int.Parse(pageSize),
                searchTerm,
                searchCriteria
            ),
            cancellationToken
        );

    [Authorize(Policy = ApiAuthorizationPolicies.LibrarianOrAdmin)]
    [HttpGet("{userId:Guid}")]
    public async Task<ActionResult<UserDetailsResponse>> GetUserById(
        Guid userId,
        CancellationToken cancellationToken
    ) => await sender.Send(new GetUserByIdQuery(userId), cancellationToken);

    [Authorize(Policy = ApiAuthorizationPolicies.LibrarianOrAdmin)]
    [HttpPut("{userId:Guid}")]
    public async Task<ActionResult> EditUser(
        Guid userId,
        [FromBody] EditUserRequest editUserRequest,
        CancellationToken cancellationToken
    )
    {
        await sender.Send(editUserRequest.ToCommand(userId), cancellationToken);
        return NoContent();
    }

    [Authorize(Policy = ApiAuthorizationPolicies.AdminOnly)]
    [HttpPatch("{userId:Guid}/role")]
    public async Task<ActionResult> SetUserRole(
        Guid userId,
        [FromBody] SetUserRoleRequest setUserRoleRequest,
        CancellationToken cancellationToken
    )
    {
        await sender.Send(setUserRoleRequest.ToCommand(userId), cancellationToken);
        return NoContent();
    }
}
