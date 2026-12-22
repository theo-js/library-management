namespace Library.Application.Features.Users.Dtos;

public sealed record class UserListItemResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    bool EmailConfirmed,
    string PhoneNumber,
    bool IsActive
) { }
