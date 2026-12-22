using Library.Application.Abstractions.Identity;
using Library.Application.Exceptions;
using Library.Domain.Exceptions;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Identity;

public sealed class UserAccountService(AppDbContext dbContext, UserManager<UserEntity> userManager)
    : IUserAccountService
{
    public async Task<Guid> RegisterAsync(RegisterUserRequest request)
    {
        // Add user
        string userName = $"{request.FirstName}{request.LastName}";
        var newUser = new UserEntity
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            EmailConfirmed = false,
            PhoneNumber = request.PhoneNumber,
        };

        (await userManager.CreateAsync(newUser, request.Password)).HandleIdentityErrors();

        // Add roles
        var roles = request.Roles.Select(role => role.ToPersistence());
        (await userManager.AddToRolesAsync(newUser, roles)).HandleIdentityErrors();

        // Return user Guid
        return newUser.Id;
    }

    public async Task UpdateRolesAsync(
        Guid userId,
        IReadOnlyCollection<Application.Common.Identity.UserRole> roles,
        CancellationToken cancellationToken
    )
    {
        // Find user
        var user =
            await userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        // Prevent removing last admin
        var existingRoles = await userManager.GetRolesAsync(user);
        bool willRemoveAdminRole =
            existingRoles.Contains(UserRole.Administrator)
            && !roles.Contains(Application.Common.Identity.UserRole.Administrator);
        if (willRemoveAdminRole)
        {
            int adminsCount = await GetAdminsCount(cancellationToken);
            if (adminsCount <= 1)
                throw new CannotDeleteLastAdminException();
        }

        // Start transaction
        await using var transaction = await dbContext.Database.BeginTransactionAsync(
            cancellationToken
        );
        try
        {
            // Remove all existing roles
            (await userManager.RemoveFromRolesAsync(user, existingRoles)).HandleIdentityErrors();

            // Add requested roles
            (
                await userManager.AddToRolesAsync(user, roles.Select(role => role.ToPersistence()))
            ).HandleIdentityErrors();

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<int> GetAdminsCount(CancellationToken cancellationToken)
    {
        return await (
            from userRole in dbContext.UserRoles
            join role in dbContext.Roles on userRole.RoleId equals role.Id
            where role.Name == UserRole.Administrator
            select userRole.UserId
        ).CountAsync(cancellationToken);
    }
}
