using Library.Application.Features.Books.Librarian.Commands.BookCopies.UpdateBookCopy;
using Library.Domain.Enums;

namespace Library.Http.Librarian.Api.Dtos.Requests;

public record class UpdateBookCopyRequest(BookCopyCondition? Condition)
{
    public UpdateBookCopyCommand ToCommand(Guid bookCopyId) => new(bookCopyId, Condition);
}
