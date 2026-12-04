using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using Library.Application.Features.Books.Librarian.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.PublishBook;

public class PublishBookCommandHandler(
    IBookRepository bookRepository,
    IBookCopyRepository bookCopyRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<PublishBookCommand, BookDetailsLibrarianDto>
{
    public async Task<BookDetailsLibrarianDto> Handle(
        PublishBookCommand publishBookCommand,
        CancellationToken cancellationToken
    )
    {
        // Get book and book copies
        var book = await bookRepository.GetByIdAsync(publishBookCommand.BookId, cancellationToken);
        if (book is null)
            throw new NotFoundException($"Book with ID {publishBookCommand.BookId} was not found.");

        var copies = await bookCopyRepository.GetByBookIdAsync(
            publishBookCommand.BookId,
            cancellationToken
        );

        // Mutate state of domain entity
        book.SetPublished(copies.Count);

        // Update persistence entity and save
        bookRepository.Update(book);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Return DTO
        return BookDetailsLibrarianDto.From(book, copies);
    }
}
