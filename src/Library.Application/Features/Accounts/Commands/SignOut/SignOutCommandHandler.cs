using Library.Application.Abstractions.Identity;
using MediatR;

namespace Library.Application.Features.Accounts.Commands.SignOut;

public class SignOutCommandHandler(ITokenService tokenService) : IRequestHandler<SignOutCommand>
{
    public async Task Handle(SignOutCommand command, CancellationToken cancellationToken)
    {
        await tokenService.RevokeRefreshTokenAsync(command.RefreshToken, cancellationToken);
    }
}
