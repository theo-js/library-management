using Library.Application.Abstractions.Identity;
using Library.Application.Common.Models;
using Library.Application.Features.Books.Catalog.Commands.CancelReservation;
using Library.Application.Features.Users.Dtos.BookReservationListItem;
using Library.Application.Features.Users.Queries.GetUserReservationHistory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Catalog.Api.Controllers;

[Route("reservations")]
[Authorize]
[ApiController]
public class ReservationsController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<
        ActionResult<PagedResult<BookReservationListItemResponse>>
    > GetUserReservationHistory(
        [FromHeader(Name = "X-Page")] string? page,
        [FromHeader(Name = "X-Page-Size")] string? pageSize,
        [FromQuery(Name = "sort")] GetUserReservationQuerySort? sort,
        CancellationToken cancellationToken
    ) =>
        await sender.Send(
            new GetUserReservationHistoryQuery(
                (Guid)currentUser.UserId!,
                sort,
                string.IsNullOrEmpty(page) ? null : int.Parse(page),
                string.IsNullOrEmpty(pageSize) ? null : int.Parse(pageSize)
            ),
            cancellationToken
        );

    [HttpDelete]
    [Route("{reservationId:Guid}")]
    [Authorize]
    public async Task<ActionResult> CancelReservation(
        Guid reservationId,
        CancellationToken cancellationToken
    )
    {
        await sender.Send(new CancelReservationCommand(reservationId), cancellationToken);
        return NoContent();
    }
}
