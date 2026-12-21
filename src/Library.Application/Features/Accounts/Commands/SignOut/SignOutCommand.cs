using MediatR;

namespace Library.Application.Features.Accounts.Commands.SignOut;

public sealed record class SignOutCommand(string RefreshToken) : IRequest { }
