using MediatR;

namespace Library.Application.Features.Accounts.Commands.Register;

public record class RegisterAccountCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? PhoneNumber
) : IRequest<Guid> { }
