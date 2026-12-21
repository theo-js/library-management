using Library.Application.Abstractions.Persistence;
using MediatR;

namespace Library.Application.Features.Users.Admin.Commands.EditUser;

public sealed record class EditUserCommand(
    Guid UserId,
    string FirstName,
    string LastName,
    string? PhoneNumber
) : IRequest
{
    public EditUserData ToEditData() => new(UserId, FirstName, LastName, PhoneNumber);
}
