using Library.Application.Abstractions.Identity;
using MediatR;

namespace Library.Application.Features.Auth.Commands.Refresh;

public class RefreshCommandHandler(ITokenService tokenService)
    : IRequestHandler<RefreshCommand, RefreshResponse>
{
    public async Task<RefreshResponse> Handle(
        RefreshCommand command,
        CancellationToken cancellationToken
    )
    {
        var tokens = await tokenService.RefreshTokensAsync(command.RefreshToken, cancellationToken);
        return new RefreshResponse(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAt,
            tokens.RefreshToken
        );
    }
}
