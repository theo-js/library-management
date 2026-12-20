namespace Library.Application.Features.Users.Admin.Queries.SearchUsers;

public record class UserSearchParameters(string SearchTerm, UserSearchCriteria SearchCriteria);
