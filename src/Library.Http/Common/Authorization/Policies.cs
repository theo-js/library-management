using Library.Application.Common.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Library.Http.Common.Authorization;

public static class ApiAuthorizationPolicies
{
    public const string LibrarianOrAdmin = "LibrarianOrAdmin";
    public const string AdminOnly = "AdminOnly";

    private static readonly IReadOnlyCollection<RoleBasedApiAuthorizationPolicy> All =
    [
        new(Name: LibrarianOrAdmin, HasRoleIn: [UserRole.Librarian, UserRole.Administrator]),
        new(Name: AdminOnly, HasRoleIn: [UserRole.Administrator]),
    ];

    public static void AddRoleBasedPolicies(this AuthorizationOptions authorizationOptions)
    {
        foreach (var policy in All)
        {
            var roles = policy.HasRoleIn.Select(
                Infrastructure.Persistence.Identity.UserRole.ToPersistence
            );

            authorizationOptions.AddPolicy(policy.Name, builder => builder.RequireRole(roles));
        }
    }
}

public sealed record RoleBasedApiAuthorizationPolicy(
    string Name,
    IReadOnlyCollection<UserRole> HasRoleIn
);
