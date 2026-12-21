using Library.Application.Common.Identity;

namespace Library.Application.Abstractions.Identity;

public interface IUserAccountService
{
    Task<Guid> RegisterAsync(RegisterUserRequest request);
}

public sealed record RegisterUserRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? PhoneNumber,
    IReadOnlyCollection<UserRole> Roles
);
