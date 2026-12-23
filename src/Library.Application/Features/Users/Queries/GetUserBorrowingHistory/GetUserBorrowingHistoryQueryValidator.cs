using FluentValidation;

namespace Library.Application.Features.Users.Queries.GetUserBorrowingHistory;

public class GetUserBorrowingHistoryQueryValidator : AbstractValidator<GetUserBorrowingHistoryQuery>
{
    private const int MAX_PAGE_SIZE = 100;

    public GetUserBorrowingHistoryQueryValidator()
    {
        RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        RuleFor(q => q.PageSize).InclusiveBetween(1, MAX_PAGE_SIZE);
    }
}
