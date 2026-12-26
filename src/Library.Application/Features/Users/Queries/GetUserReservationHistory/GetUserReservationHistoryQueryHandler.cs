using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos.BookReservationListItem;
using MediatR;

namespace Library.Application.Features.Users.Queries.GetUserReservationHistory;

public class GetUserReservationHistoryQueryHandler(
    TimeProvider timeProvider,
    IBookReservationRepository bookReservationRepository
) : IRequestHandler<GetUserReservationHistoryQuery, PagedResult<BookReservationListItemResponse>>
{
    private const int DEFAULT_PAGE = 1;
    private const int DEFAULT_PAGE_SIZE = 10;

    public async Task<PagedResult<BookReservationListItemResponse>> Handle(
        GetUserReservationHistoryQuery query,
        CancellationToken cancellationToken
    )
    {
        var history = await bookReservationRepository.GetUserReservationHistoryAsync(
            query.UserId,
            query.Sort ?? GetUserReservationQuerySort.RequestedAtAsc,
            query.Page ?? DEFAULT_PAGE,
            query.PageSize ?? DEFAULT_PAGE_SIZE,
            cancellationToken
        );

        var now = timeProvider.GetUtcNow().UtcDateTime;
        return new PagedResult<BookReservationListItemResponse>(
            [
                .. history.Items.Select(entry =>
                    BookReservationListItemResponse.FromDomain(
                        entry.Reservation,
                        entry.FulfilledByBorrowing,
                        now
                    )
                ),
            ],
            history.TotalCount,
            history.TotalPages,
            history.Page,
            history.PageSize
        );
    }
}
