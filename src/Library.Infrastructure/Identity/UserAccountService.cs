using Library.Application.Abstractions.Identity;
using Library.Infrastructure.Persistence.Entities;
using Library.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Identity;

public sealed class UserAccountService(UserManager<UserEntity> userManager) : IUserAccountService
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
        };

        HandleIdentityErrors(await userManager.CreateAsync(newUser, request.Password));

        // Add roles
        var roles = request.Roles.Select(role => role.ToPersistence());
        HandleIdentityErrors(await userManager.AddToRolesAsync(newUser, roles));

        // Return user Guid
        return newUser.Id;
    }

    private static void HandleIdentityErrors(IdentityResult identityResult)
    {
        if (!identityResult.Succeeded)
        {
            var errors = string.Join(", ", identityResult.Errors.Select(e => e.Description));
            throw new FluentValidation.ValidationException(
                identityResult.Errors.Select(e => new FluentValidation.Results.ValidationFailure(
                    e.Code,
                    e.Description
                ))
            );
        }
    }
}
