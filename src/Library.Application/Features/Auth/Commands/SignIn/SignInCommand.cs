using MediatR;

namespace Library.Application.Features.Auth.Commands.SignIn;

public record class SignInCommand(string Email, string Password) : IRequest<SignInResponse> { }
