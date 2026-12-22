using FluentValidation;

namespace Library.Application.Features.Users.Queries.SearchUsers;

public class SearchUsersQueryValidator : AbstractValidator<SearchUsersQuery>
{
    private const int MAX_PAGE_SIZE = 100;

    public SearchUsersQueryValidator()
    {
        RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        RuleFor(q => q.PageSize).InclusiveBetween(1, MAX_PAGE_SIZE);
    }
}
