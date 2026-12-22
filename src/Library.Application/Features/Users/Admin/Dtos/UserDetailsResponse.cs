using Library.Application.Common.Identity;

namespace Library.Application.Features.Users.Admin.Dtos;

public record class UserDetailsResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    bool EmailConfirmed,
    string PhoneNumber,
    bool IsActive,
    UserRole role,
    UserListItemUserResponse? CreatedBy,
    DateTime CreatedAt,
    UserListItemUserResponse? UpdatedBy,
    DateTime? UpdatedAt,
    UserListItemUserResponse? DeletedBy,
    DateTime? DeletedAt
) { }

public sealed record class UserListItemUserResponse(Guid Id, string FirstName, string LastName) { }
