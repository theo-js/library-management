using Library.Application.Abstractions.Identity;
using Library.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Identity;

public sealed class UserAccountService(UserManager<UserEntity> userManager) : IUserAccountService
{
    public async Task<Guid> RegisterAsync(RegisterUserRequest request)
    {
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

        var result = await userManager.CreateAsync(newUser, request.Password);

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
}
