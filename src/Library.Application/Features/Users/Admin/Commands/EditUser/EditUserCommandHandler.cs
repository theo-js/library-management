using Library.Application.Abstractions.Persistence;
using MediatR;

namespace Library.Application.Features.Users.Admin.Commands.EditUser;

public class EditUserCommandHandler(IUserRepository userRepository)
    : IRequestHandler<EditUserCommand>
{
    public async Task Handle(EditUserCommand command, CancellationToken cancellationToken)
    {
        await userRepository.UpdateAsync(command.ToEditData(), cancellationToken);
    }
}
