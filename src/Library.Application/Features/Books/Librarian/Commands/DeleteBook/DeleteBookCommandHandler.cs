using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.DeleteBook;

public class DeleteBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteBookCommand>
{
    public async Task Handle(DeleteBookCommand deleteBookCommand, CancellationToken ct)
    {
        bool isDeleted = await bookRepository.SoftDeleteAsync(deleteBookCommand.BookId, ct);
        if (!isDeleted)
            throw new NotFoundException($"Book with ID {deleteBookCommand.BookId} was not found.");

        await unitOfWork.SaveChangesAsync(ct);
    }
}
