using Library.Application.Common.Models;
using Library.Application.Features.Books.Catalog.Dtos;
using Library.Application.Features.Books.Catalog.Queries.GetBookById;
using Library.Application.Features.Books.Catalog.Queries.SearchBooks;
using Library.Application.Features.Books.Common.Queries.SearchBooks;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Catalog.Api.Controllers.Books;

[Route("books")]
[ApiController]
public class BooksController(
    SearchBooksQueryHandler searchBooksQueryHandler,
    GetBookByIdQueryHandler getBookByIdQueryHandler
) : ControllerBase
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
        var pagedResult = await searchBooksQueryHandler.Handle(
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
        var bookResponse = await getBookByIdQueryHandler.Handle(new(bookId), cancellationToken);

        if (bookResponse is null)
            return NotFound();

        return Ok(bookResponse);
    }
}
