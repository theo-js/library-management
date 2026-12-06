using Library.Domain.Enums;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.BookCopies.UpdateBookCopy;

public record class UpdateBookCopyCommand(Guid BookCopyId, BookCopyCondition? Condition)
    : IRequest { }
