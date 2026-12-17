using Library.Application.Abstractions.Identity;
using Library.Application.Exceptions;
using Library.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Persistence.Identity.Services;

public class IdentityService(UserManager<UserEntity> userManager) : IIdentityService
{
    public async Task<Guid> CreateUserAsync(
        string firstName,
        string lastName,
        string email,
        string password
    )
    {
        string userName = firstName + lastName;
        UserEntity newUser = new()
        {
            UserName = userName,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
        };
        var result = await userManager.CreateAsync(newUser, password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new FluentValidation.ValidationException(
                result.Errors.Select(e => new FluentValidation.Results.ValidationFailure(
                    e.Code,
                    e.Description
                ))
            );
        }

        return newUser.Id;
    }

    public async Task<string> GenerateEmailConfirmationTokenAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            throw new NotFoundException($"User with ID {userId} was not found.");

        return await userManager.GenerateEmailConfirmationTokenAsync(user);
    }
}
