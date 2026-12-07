using Library.Application.Features.Books.Librarian.Commands.BookCopies.AddBookCopy;
using Library.Domain.Enums;

namespace Library.Http.Librarian.Api.Dtos.Requests;

public record class AddBookCopyRequest(BookCopyCondition? Condition)
{
    public AddBookCopyCommand ToCommand(Guid bookId) => new(bookId, Condition);
}
