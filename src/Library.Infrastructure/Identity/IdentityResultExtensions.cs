using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Identity;

public static class IdentityResultExtensions
{
    public static void HandleIdentityErrors(this IdentityResult identityResult)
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
