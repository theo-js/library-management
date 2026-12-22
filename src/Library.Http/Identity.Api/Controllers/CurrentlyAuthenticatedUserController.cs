using Library.Application.Abstractions.Identity;
using Library.Application.Features.Users.Admin.Dtos;
using Library.Application.Features.Users.Admin.Queries.GetUserById;
using Library.Http.Identity.Api.Dtos.Requests;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
}
