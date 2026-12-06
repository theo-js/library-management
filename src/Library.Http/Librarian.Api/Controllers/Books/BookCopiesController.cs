using Library.Application.Features.Books.Librarian.Commands.BookCopies.UpdateBookCopy;
using Library.Http.Librarian.Api.Dtos.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Library.Http.Librarian.Api.Controllers.Books
{
    [Route("book-copies")]
    [ApiController]
    public class BookCopiesController(ISender sender) : ControllerBase
    {
        [HttpPut]
        [Route("{bookCopyId:Guid}")]
        public async Task<ActionResult> UpdateBookCopy(
            Guid bookCopyId,
            [FromBody] UpdateBookCopyRequest updateBookCopyRequest,
            CancellationToken cancellationToken
        )
        {
            await sender.Send(
                new UpdateBookCopyCommand(bookCopyId, updateBookCopyRequest.Condition),
                cancellationToken
            );
            return NoContent();
        }
    }
}
