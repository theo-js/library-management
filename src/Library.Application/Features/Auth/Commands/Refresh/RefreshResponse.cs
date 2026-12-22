namespace Library.Application.Features.Auth.Commands.Refresh;

public sealed record class RefreshResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken
) { }
