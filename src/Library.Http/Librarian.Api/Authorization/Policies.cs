using Library.Application.Common.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Library.Http.Librarian.Api.Authorization;

public static class ApiAuthorizationPolicies
{
    private static readonly RoleBasedApiAuthorizationPolicy LibrarianOrAdmin = new(
        Name: "LibrarianOrAdmin",
        HasRoleIn: [UserRole.Librarian, UserRole.Administrator]
    );
    private static readonly RoleBasedApiAuthorizationPolicy AdminOnly = new(
        Name: "AdminOnly",
        HasRoleIn: [UserRole.Administrator]
    );

    private static IReadOnlyCollection<RoleBasedApiAuthorizationPolicy> All =>
        [LibrarianOrAdmin, AdminOnly];

    public static void AddRoleBasedPolicies(this AuthorizationOptions authorizationOptions)
    {
        // Register policies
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

        // Set default & fallback
        authorizationOptions.FallbackPolicy = authorizationOptions.GetPolicy(LibrarianOrAdmin.Name);
        authorizationOptions.DefaultPolicy = authorizationOptions.GetPolicy(LibrarianOrAdmin.Name)!;
    }
}

public sealed record class RoleBasedApiAuthorizationPolicy(
    string Name,
    IReadOnlyCollection<UserRole> HasRoleIn
) { }
