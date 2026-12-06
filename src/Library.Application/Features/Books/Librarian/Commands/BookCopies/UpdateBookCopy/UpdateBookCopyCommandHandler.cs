using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.BookCopies.UpdateBookCopy;

public class UpdateBookCopyCommandHandler(
    IBookCopyRepository bookCopyRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateBookCopyCommand>
{
    public async Task Handle(UpdateBookCopyCommand updateBookCopyCommand, CancellationToken ct)
    {
        var bookCopy = await bookCopyRepository.GetByIdAsync(updateBookCopyCommand.BookCopyId, ct);
        if (bookCopy is null)
            throw new NotFoundException(
                $"Book copy with ID {updateBookCopyCommand.BookCopyId} was not found."
            );

        bookCopy.Update(new() { Condition = updateBookCopyCommand.Condition });

        bookCopyRepository.Update(bookCopy);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
