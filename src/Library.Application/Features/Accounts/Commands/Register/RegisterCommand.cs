using MediatR;

namespace Library.Application.Features.Accounts.Commands.Register;

public record class RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password
) : IRequest<Guid> { }
