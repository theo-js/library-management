using Library.Application.Abstractions.Persistence;
using Library.Application.Features.Books.Librarian.Dtos.BookCopies;
using Library.Domain.Entities;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.BookCopies.AddBookCopy;

public class AddBookCopyCommandHandler(
    IBookCopyRepository bookCopyRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<AddBookCopyCommand, BookCopyDetailsLibrarianDto>
{
    public async Task<BookCopyDetailsLibrarianDto> Handle(
        AddBookCopyCommand addBookCopyCommand,
        CancellationToken ct
    )
    {
        BookCopy bookCopy = BookCopy.Create(new() { Condition = addBookCopyCommand.Condition });
        bookCopyRepository.AddToBook(bookCopy, addBookCopyCommand.BookId);
        await unitOfWork.SaveChangesAsync(ct);

        return BookCopyDetailsLibrarianDto.From(bookCopy);
    }
}
