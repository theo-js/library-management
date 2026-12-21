using Library.Application.Abstractions.Identity;
using Library.Application.Common.Identity;
using MediatR;

namespace Library.Application.Features.Accounts.Commands.Register;

public class RegisterAccountCommandHandler(IUserAccountService userAccountService)
    : IRequestHandler<RegisterAccountCommand, Guid>
{
    public async Task<Guid> Handle(RegisterAccountCommand registerCommand, CancellationToken ct)
    {
        // Register user account
        return await userAccountService.RegisterAsync(
            new RegisterUserRequest(
                registerCommand.FirstName,
                registerCommand.LastName,
                registerCommand.Email,
                registerCommand.Password,
                registerCommand.PhoneNumber,
                [UserRole.Visitor]
            )
        );

        // Send email for verification
    }
}
