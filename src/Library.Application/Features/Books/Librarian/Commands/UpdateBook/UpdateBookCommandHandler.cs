using System;
using FluentValidation;
using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.UpdateBook;

public class UpdateBookCommandHandler(
    UpdateBookCommandValidator validator,
    IBookRepository bookRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateBookCommand>
{
    public async Task Handle(UpdateBookCommand command, CancellationToken ct)
    {
        await validator.ValidateAndThrowAsync(command, cancellationToken: ct);

        var book = await bookRepository.GetByIdAsync(command.BookId, ct);
        if (book is null)
            throw new NotFoundException($"Book with ID {command.BookId} was not found.");

        book.Update(command.ToBookUpdateProps());

        bookRepository.Update(book);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
