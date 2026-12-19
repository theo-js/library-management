using Library.Application.Common.Identity;

namespace Library.Application.Abstractions.Identity;

public interface IUserAuthenticator
{
    Task<AuthenticatedUser> AuthenticateAsync(
        string email,
        string password,
        CancellationToken cancellationToken
    );
}

public sealed record AuthenticatedUser(Guid Id, string Email, IReadOnlyCollection<UserRole> Roles);
