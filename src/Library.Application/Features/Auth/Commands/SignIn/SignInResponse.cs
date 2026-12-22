namespace Library.Application.Features.Auth.Commands.SignIn;

public record class SignInResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken
) { }
