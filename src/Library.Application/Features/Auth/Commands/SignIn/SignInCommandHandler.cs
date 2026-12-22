using Library.Application.Abstractions.Identity;
using MediatR;

namespace Library.Application.Features.Auth.Commands.SignIn;

public class SignInCommandHandler(IUserAuthenticator userAuthenticator, ITokenService tokenService)
    : IRequestHandler<SignInCommand, SignInResponse>
{
    public async Task<SignInResponse> Handle(
        SignInCommand signInCommand,
        CancellationToken cancellationToken
    )
    {
        var authenticatedUser = await userAuthenticator.AuthenticateAsync(
            signInCommand.Email,
            signInCommand.Password,
            cancellationToken
        );

        var authTokens = await tokenService.GenerateTokensAsync(
            authenticatedUser,
            cancellationToken
        );

        return new SignInResponse(
            authTokens.AccessToken,
            authTokens.AccessTokenExpiresAt,
            authTokens.RefreshToken
        );
    }
}
