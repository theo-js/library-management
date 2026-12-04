using Library.Application.Features.Books.Librarian.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.ArchiveBook;

public record class ArchiveBookCommand(Guid BookId) : IRequest<BookDetailsLibrarianDto> { }
