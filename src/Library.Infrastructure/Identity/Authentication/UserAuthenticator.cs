using Library.Application.Abstractions.Identity;
using Library.Application.Exceptions;
using Library.Infrastructure.Persistence.Entities;
using Library.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Identity.Authentication;

public class UserAuthenticator(
    UserManager<UserEntity> userManager,
    SignInManager<UserEntity> signInManager
) : IUserAuthenticator
{
    public async Task<AuthenticatedUser> AuthenticateAsync(
        string email,
        string password,
        CancellationToken cancellationToken
    )
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
            throw new NotFoundException("Incorrect credentials.");

        if (!await userManager.CheckPasswordAsync(user, password))
            throw new NotFoundException("Incorrect credentials.");

        // TODO implement email address verification
        // if (!await userManager.IsEmailConfirmedAsync(user))
        //     throw new ForbiddenException("Email address not confirmed.");

        var result = await signInManager.CheckPasswordSignInAsync(
            user,
            password,
            lockoutOnFailure: false
        );
        if (!result.Succeeded)
            throw new NotFoundException("Incorrect credentials.");

        var roles = (await userManager.GetRolesAsync(user)).Select(r => UserRole.ToApplication(r));
        return new AuthenticatedUser(user.Id, user.Email!, [.. roles]);
    }
}
