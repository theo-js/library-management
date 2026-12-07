using Library.Application.Common.Models;
using Library.Application.Features.Books.Common.Queries.SearchBooks;
using Library.Application.Features.Books.Librarian.Commands.AddBook;
using Library.Application.Features.Books.Librarian.Commands.ArchiveBook;
using Library.Application.Features.Books.Librarian.Commands.BookCopies.AddBookCopy;
using Library.Application.Features.Books.Librarian.Commands.DeleteBook;
using Library.Application.Features.Books.Librarian.Commands.PublishBook;
using Library.Application.Features.Books.Librarian.Commands.UpdateBook;
using Library.Application.Features.Books.Librarian.Dtos;
using Library.Application.Features.Books.Librarian.Dtos.BookCopies;
using Library.Application.Features.Books.Librarian.Queries.GetBookById;
using Library.Application.Features.Books.Librarian.Queries.SearchBooks;
using Library.Http.Librarian.Api.Dtos.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Librarian.Api.Controllers.Books;

[Route("books")]
[ApiController]
public class BooksController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookListItemLibrarianDto>>> SearchAllBooks(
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
    public async Task<ActionResult<BookDetailsLibrarianDto>> GetBookDetails(
        Guid bookId,
        CancellationToken cancellationToken
    )
    {
        var bookResponse = await sender.Send(new GetBookByIdQuery(bookId), cancellationToken);

        if (bookResponse is null)
            return NotFound();

        return Ok(bookResponse);
    }

    [HttpPut]
    [Route("{bookId:Guid}")]
    public async Task<ActionResult> UpdateBook(
        Guid bookId,
        [FromBody] UpdateBookRequest updateBookRequest,
        CancellationToken cancellationToken
    )
    {
        await sender.Send(updateBookRequest.ToCommand(bookId), cancellationToken);
        return NoContent();
    }

    [HttpPost]
    public Task<BookDetailsLibrarianDto> AddBook(
        [FromBody] AddBookCommand command,
        CancellationToken ct
    )
    {
        return sender.Send(command, ct);
    }

    [HttpPost]
    [Route("{bookId:Guid}/copies")]
    public async Task<ActionResult<BookCopyDetailsLibrarianDto>> AddBookCopy(
        Guid bookId,
        [FromBody] AddBookCopyRequest addBookCopyRequest,
        CancellationToken cancellationToken
    )
    {
        return await sender.Send(
            new AddBookCopyCommand(bookId, addBookCopyRequest.Condition),
            cancellationToken
        );
    }

    [HttpPost]
    [Route("{bookId:Guid}/publish")]
    public async Task<ActionResult<BookDetailsLibrarianDto>> PublishBook(
        Guid bookId,
        CancellationToken cancellationToken
    )
    {
        return await sender.Send(new PublishBookCommand(bookId), cancellationToken);
    }

    [HttpPost]
    [Route("{bookId:Guid}/archive")]
    public async Task<ActionResult<BookDetailsLibrarianDto>> ArchiveBook(
        Guid bookId,
        CancellationToken cancellationToken
    )
    {
        return await sender.Send(new ArchiveBookCommand(bookId), cancellationToken);
    }

    [HttpDelete]
    [Route("{bookId:Guid}")]
    public async Task<ActionResult> DeleteBook(Guid bookId, CancellationToken cancellationToken)
    {
        await sender.Send(new DeleteBookCommand(bookId), cancellationToken);
        return NoContent();
    }
}
