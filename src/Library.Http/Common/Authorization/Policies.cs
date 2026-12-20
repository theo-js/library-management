using Library.Application.Common.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Library.Http.Common.Authorization;

public static class ApiAuthorizationPolicies
{
    public static readonly RoleBasedApiAuthorizationPolicy LibrarianOrAdmin = new(
        Name: "LibrarianOrAdmin",
        HasRoleIn: [UserRole.Librarian, UserRole.Administrator]
    );
    public static readonly RoleBasedApiAuthorizationPolicy AdminOnly = new(
        Name: "AdminOnly",
        HasRoleIn: [UserRole.Administrator]
    );

    private static IReadOnlyCollection<RoleBasedApiAuthorizationPolicy> All =>
        [LibrarianOrAdmin, AdminOnly];

    /// Register policies
    public static void AddRoleBasedPolicies(this AuthorizationOptions authorizationOptions)
    {
        foreach (RoleBasedApiAuthorizationPolicy policy in All)
        {
            var roles = policy.HasRoleIn.Select(role =>
                Infrastructure.Persistence.Identity.UserRole.ToPersistence(role)
            );
            authorizationOptions.AddPolicy(
                policy.Name,
                authorizationPolicy => authorizationPolicy.RequireRole(roles)
            );
        }
    }
}

public sealed record class RoleBasedApiAuthorizationPolicy(
    string Name,
    IReadOnlyCollection<UserRole> HasRoleIn
) { }
