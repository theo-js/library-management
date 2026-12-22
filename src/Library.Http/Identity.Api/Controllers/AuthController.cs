using Library.Application.Features.Auth.Commands.Refresh;
using Library.Application.Features.Auth.Commands.SignIn;
using Library.Application.Features.Auth.Commands.SignOut;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Identity.Api.Controllers;

[Route("auth")]
[ApiController]
public class AuthController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Route("signin")]
    public async Task<ActionResult<SignInResponse>> SignIn(
        [FromBody] SignInCommand signInCommand,
        CancellationToken cancellationToken
    ) => await sender.Send(signInCommand, cancellationToken);

    [HttpPost]
    [Route("refresh")]
    public async Task<ActionResult<RefreshResponse>> RefreshSession(
        [FromBody] RefreshCommand refreshCommand,
        CancellationToken cancellationToken
    ) => await sender.Send(refreshCommand, cancellationToken);

    [HttpPost]
    [Route("signout")]
    public async Task SignOut(
        [FromBody] SignOutCommand signOutCommand,
        CancellationToken cancellationToken
    ) => await sender.Send(signOutCommand, cancellationToken);
}
