namespace Library.Infrastructure.Persistence.Identity;

public static class UserRole
{
    public const string Visitor = "Visitor";
    public const string Librarian = "Librarian";
    public const string Administrator = "Administrator";

    public static string[] All => [Visitor, Librarian, Administrator];

    public static string ToPersistence(this Application.Common.Identity.UserRole userRole)
    {
        return userRole switch
        {
            Application.Common.Identity.UserRole.Visitor => Visitor,
            Application.Common.Identity.UserRole.Librarian => Librarian,
            Application.Common.Identity.UserRole.Administrator => Administrator,
            _ => throw new MissingMemberException(),
        };
    }

    public static Application.Common.Identity.UserRole ToApplication(string userRole)
    {
        return userRole switch
        {
            Visitor => Application.Common.Identity.UserRole.Visitor,
            Librarian => Application.Common.Identity.UserRole.Librarian,
            Administrator => Application.Common.Identity.UserRole.Administrator,
            _ => throw new MissingMemberException(),
        };
    }
}
