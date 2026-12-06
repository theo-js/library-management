using Library.Application.Features.Books.Librarian.Dtos.BookCopies;
using Library.Domain.Enums;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.BookCopies.AddBookCopy;

public record class AddBookCopyCommand(Guid BookId, BookCopyCondition? Condition)
    : IRequest<BookCopyDetailsLibrarianDto> { }
