namespace Library.Application.Features.Accounts.Commands.SignIn;

public record class SignInResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken
) { }
