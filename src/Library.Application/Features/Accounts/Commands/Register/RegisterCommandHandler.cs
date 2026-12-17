using FluentValidation;
using Library.Application.Abstractions.Identity;
using MediatR;

namespace Library.Application.Features.Accounts.Commands.Register;

public class RegisterCommandHandler(
    RegisterCommandValidator registerCommandValidator,
    IIdentityService identityService
) : IRequestHandler<RegisterCommand, Guid>
{
    public async Task<Guid> Handle(RegisterCommand registerCommand, CancellationToken ct)
    {
        await registerCommandValidator.ValidateAndThrowAsync(
            registerCommand,
            cancellationToken: ct
        );

        return await identityService.CreateUserAsync(
            registerCommand.FirstName,
            registerCommand.LastName,
            registerCommand.Email,
            registerCommand.Password
        );

        // TODO: send email for verification
    }
}
