using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.DeleteBook;

public record class DeleteBookCommand(Guid BookId) : IRequest<bool>;
