namespace Library.Application.Features.Users.Admin.Dtos;

public sealed record class UserListItemResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    bool EmailConfirmed,
    string PhoneNumber,
    UserListItemUserResponse? CreatedBy,
    DateTime CreatedAt,
    UserListItemUserResponse? UpdatedBy,
    DateTime? UpdatedAt,
    UserListItemUserResponse? DeletedBy,
    DateTime? DeletedAt
) { }

public sealed record class UserListItemUserResponse(Guid Id, string FirstName, string LastName) { }
