using Library.Application.Abstractions.Identity;
using MediatR;

namespace Library.Application.Features.Users.Admin.Commands.SetRole;

public class SetUserRoleCommandHandler(
    IUserAccountService userAccountService,
    ITokenService tokenService
) : IRequestHandler<SetUserRoleCommand>
{
    public async Task Handle(SetUserRoleCommand command, CancellationToken cancellationToken)
    {
        // Update role
        await userAccountService.UpdateRolesAsync(
            command.UserId,
            [command.Role],
            cancellationToken
        );

        // Revoke active refresh tokens for this user
        await tokenService.RevokeActiveRefreshTokensForUserAsync(command.UserId, cancellationToken);
    }
}
