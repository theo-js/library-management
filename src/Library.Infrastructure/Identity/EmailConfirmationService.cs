using Library.Application.Abstractions.Identity;
using Library.Application.Exceptions;
using Library.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Identity;

public class EmailConfirmationService(UserManager<UserEntity> userManager)
    : IEmailConfirmationService
{
    public async Task<string> GenerateTokenAsync(Guid userId)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            throw new NotFoundException($"User with ID {userId} was not found.");

        return await userManager.GenerateEmailConfirmationTokenAsync(user);
    }

    public async Task ConfirmEmailAsync(Guid userId, string token)
    {
        var user =
            await userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        var result = await userManager.ConfirmEmailAsync(user, token);

        if (!result.Succeeded)
            throw new EmailConfirmationException(
                "The email confirmation link is invalid, expired, or has already been used."
            );
    }
}
