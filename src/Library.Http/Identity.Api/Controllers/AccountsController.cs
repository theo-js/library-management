using Library.Application.Features.Accounts.Commands.Register;
using Library.Application.Features.Accounts.Commands.SignIn;
using Library.Application.Features.Accounts.Commands.SignOut;
using Library.Http.Identity.Api.Dtos.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Identity.Api.Controllers;

[Route("accounts")]
[ApiController]
public class AccountsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Route("register")]
    public async Task<ActionResult<RegisterAccountResponse>> RegisterAccount(
        [FromBody] RegisterAccountCommand registerCommand,
        CancellationToken cancellationToken
    ) => new RegisterAccountResponse(await sender.Send(registerCommand, cancellationToken));

    [HttpPost]
    [Route("signin")]
    public async Task<ActionResult<SignInResponse>> SignIn(
        [FromBody] SignInCommand signInCommand,
        CancellationToken cancellationToken
    ) => await sender.Send(signInCommand, cancellationToken);

    [HttpPost]
    [Route("signout")]
    public async Task SignOut(
        [FromBody] SignOutCommand signOutCommand,
        CancellationToken cancellationToken
    ) => await sender.Send(signOutCommand, cancellationToken);
}
