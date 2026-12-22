using MediatR;

namespace Library.Application.Features.Auth.Commands.SignOut;

public sealed record class SignOutCommand(string RefreshToken) : IRequest { }
