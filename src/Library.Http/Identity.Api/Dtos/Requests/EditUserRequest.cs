using Library.Application.Features.Users.Commands.EditUser;

namespace Library.Http.Identity.Api.Dtos.Requests;

public sealed record class EditUserRequest(string FirstName, string LastName, string? PhoneNumber)
{
    public EditUserCommand ToCommand(Guid userId) => new(userId, FirstName, LastName, PhoneNumber);
}
