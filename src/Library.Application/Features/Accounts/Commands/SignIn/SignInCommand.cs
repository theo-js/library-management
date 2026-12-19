using MediatR;

namespace Library.Application.Features.Accounts.Commands.SignIn;

public record class SignInCommand(string Email, string Password) : IRequest<SignInResponse> { }
