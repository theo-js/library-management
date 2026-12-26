using FluentValidation;

namespace Library.Application.Features.Users.Queries.GetUserReservationHistory;

public class GetUserReservationHistoryQueryValidator
    : AbstractValidator<GetUserReservationHistoryQuery>
{
    private const int MAX_PAGE_SIZE = 100;

    public GetUserReservationHistoryQueryValidator()
    {
        RuleFor(q => q.Page).GreaterThanOrEqualTo(1);
        RuleFor(q => q.PageSize).InclusiveBetween(1, MAX_PAGE_SIZE);
    }
}
