using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Models;
using Library.Application.Exceptions;
using Library.Application.Features.Users.Admin.Dtos;
using Library.Application.Features.Users.Admin.Queries.SearchUsers;
using Library.Infrastructure.Extensions;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Identity;
using Library.Infrastructure.Persistence.Mappers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class UserRepository(AppDbContext dbContext, UserManager<UserEntity> userManager)
    : IUserRepository
{
    public async Task<PagedResult<UserListItemResponse>> GetAllAsync(
        int page,
        int pageSize,
        UserSearchParameters? userSearchParameters,
        CancellationToken cancellationToken
    )
    {
        var query = dbContext.Users.AsQueryable();

        if (userSearchParameters is not null)
        {
            query = userSearchParameters.SearchCriteria switch
            {
                UserSearchCriteria.FullName => query.Where(user =>
                    EF.Functions.Like(
                        user.FirstName + " " + user.LastName,
                        $"%{userSearchParameters.SearchTerm}%"
                    )
                ),
                UserSearchCriteria.Email => query.Where(user =>
                    EF.Functions.Like(user.Email, $"%{userSearchParameters.SearchTerm}%")
                ),
                _ => query,
            };
        }

        return await query
            // TODO accept sort options
            .OrderBy(user => user.Id)
            .Select(user => new UserListItemResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email ?? "",
                user.EmailConfirmed,
                user.PhoneNumber ?? "",
                user.IsActive
            ))
            .ToPagedResultAsync(page, pageSize, cancellationToken);
    }

    public async Task<UserDetailsResponse?> GetByIdAsync(
        Guid UserId,
        CancellationToken cancellationToken
    )
    {
        var user = await dbContext
            .Users.Include(user => user.CreatedBy)
            .Include(user => user.UpdatedBy)
            .Include(user => user.DeletedBy)
            .Where(user => user.Id == UserId)
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
            return null;

        var roles = await userManager.GetRolesAsync(user);
        return new UserDetailsResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email ?? "",
            user.EmailConfirmed,
            user.PhoneNumber ?? "",
            user.IsActive,
            role: UserRole.ToApplication(roles[0]), // Modify if we ever accept multiple roles
            user.CreatedBy != null
                ? new(user.CreatedBy.Id, user.CreatedBy.FirstName, user.CreatedBy.LastName)
                : null,
            user.CreatedAt,
            user.UpdatedBy != null
                ? new(user.UpdatedBy.Id, user.UpdatedBy.FirstName, user.UpdatedBy.LastName)
                : null,
            user.UpdatedAt,
            user.DeletedBy != null
                ? new(user.DeletedBy.Id, user.DeletedBy.FirstName, user.DeletedBy.LastName)
                : null,
            user.DeletedAt
        );
    }

    public async Task UpdateAsync(EditUserData editData, CancellationToken cancellationToken)
    {
        var user =
            await dbContext
                .Users.Where(user => user.Id == editData.UserId)
                .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"User with ID {editData.UserId} was not found.");

        user.UpdateFromEditData(editData);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
