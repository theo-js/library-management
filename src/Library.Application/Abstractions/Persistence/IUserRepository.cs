using Library.Application.Common.Models;
using Library.Application.Features.Users.Admin.Dtos;
using Library.Application.Features.Users.Admin.Queries.SearchUsers;

namespace Library.Application.Abstractions.Persistence;

public interface IUserRepository
{
    public Task<PagedResult<UserListItemResponse>> GetAllAsync(
        int page,
        int pageSize,
        UserSearchParameters? userSearchParameters,
        CancellationToken cancellationToken
    );

    public Task<UserDetailsResponse?> GetByIdAsync(
        Guid UserId,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Accept modifications and save
    /// </summary>
    public Task UpdateAsync(EditUserData editData, CancellationToken cancellationToken);
}

/// <summary>
/// Accept modifications and save
/// </summary>
public sealed record class EditUserData(
    Guid UserId,
    string FirstName,
    string LastName,
    string? PhoneNumber
) { }
