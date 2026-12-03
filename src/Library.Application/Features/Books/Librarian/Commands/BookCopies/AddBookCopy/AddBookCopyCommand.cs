using Library.Application.Features.Books.Librarian.Dtos.BookCopies;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.BookCopies.AddBookCopy;

public record class AddBookCopyCommand(Guid BookId) : IRequest<BookCopyDetailsLibrarianDto> { }
