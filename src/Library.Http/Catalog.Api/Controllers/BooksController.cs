using Library.Application.Abstractions.Identity;
using Library.Application.Common.Models;
using Library.Application.Features.Books.Catalog.Commands.CancelReservation;
using Library.Application.Features.Books.Catalog.Commands.SubmitReservation;
using Library.Application.Features.Books.Catalog.Dtos;
using Library.Application.Features.Books.Catalog.Queries.GetBookById;
using Library.Application.Features.Books.Catalog.Queries.SearchBooks;
using Library.Application.Features.Books.Common.Queries.SearchBooks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Catalog.Api.Controllers;

[Route("books")]
[ApiController]
public class BooksController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookListItemCatalogDto>>> SearchAllBooks(
        [FromHeader(Name = "X-Page")] string? page,
        [FromHeader(Name = "X-Page-Size")] string? pageSize,
        [FromQuery(Name = "s")] string? searchTerm,
        [FromQuery(Name = "c")] SearchCriteria? searchCriteria,
        CancellationToken cancellationToken
    )
    {
        var pagedResult = await sender.Send(
            new SearchBooksQuery(
                string.IsNullOrEmpty(page) ? null : int.Parse(page),
                string.IsNullOrEmpty(pageSize) ? null : int.Parse(pageSize),
                searchTerm,
                searchCriteria
            ),
            cancellationToken
        );

        return Ok(pagedResult);
    }

    [HttpGet]
    [Route("{bookId:Guid}")]
    public async Task<ActionResult<BookDetailsCatalogDto>> GetBookDetails(
        Guid bookId,
        CancellationToken cancellationToken
    )
    {
        var bookResponse = await sender.Send(new GetBookByIdQuery(bookId), cancellationToken);

        if (bookResponse is null)
            return NotFound();

        return Ok(bookResponse);
    }

    [HttpPost]
    [Route("{bookId:Guid}/reservations")]
    [Authorize]
    public async Task<ActionResult<SubmitReservationResponse>> SubmitReservation(
        Guid bookId,
        CancellationToken cancellationToken
    ) =>
        await sender.Send(
            new SubmitReservationCommand(bookId, (Guid)currentUser.UserId!),
            cancellationToken
        );

    [HttpDelete]
    [Route("reservations/{reservationId:Guid}")]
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
