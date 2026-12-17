using System;

namespace Library.Infrastructure.Persistence.Identity;

public static class UserRole
{
    public const string Visitor = "Visitor";
    public const string Librarian = "Librarian";
    public const string Administrator = "Administrator";

    public static string[] All => [Visitor, Librarian, Administrator];
}
