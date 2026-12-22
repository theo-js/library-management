using MediatR;

namespace Library.Application.Features.Auth.Commands.Refresh;

public sealed record class RefreshCommand(string RefreshToken) : IRequest<RefreshResponse> { }
