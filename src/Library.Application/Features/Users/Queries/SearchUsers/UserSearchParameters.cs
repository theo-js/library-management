namespace Library.Application.Features.Users.Queries.SearchUsers;

public record class UserSearchParameters(string SearchTerm, UserSearchCriteria SearchCriteria);
