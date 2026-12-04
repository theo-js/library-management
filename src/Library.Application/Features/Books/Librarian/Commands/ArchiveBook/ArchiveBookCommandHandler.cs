using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using Library.Application.Features.Books.Librarian.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.ArchiveBook;

public class ArchiveBookCommandHandler(
    IBookRepository bookRepository,
    IBookCopyRepository bookCopyRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<ArchiveBookCommand, BookDetailsLibrarianDto>
{
    public async Task<BookDetailsLibrarianDto> Handle(
        ArchiveBookCommand archiveBookCommand,
        CancellationToken cancellationToken
    )
    {
        // Get book and book copies
        var book = await bookRepository.GetByIdAsync(archiveBookCommand.BookId, cancellationToken);
        if (book is null)
            throw new NotFoundException($"Book with ID {archiveBookCommand.BookId} was not found.");

        var copies = await bookCopyRepository.GetByBookIdAsync(
            archiveBookCommand.BookId,
            cancellationToken
        );

        // Mutate state of domain entity
        book.SetArchived();

        // Update persistence entity and save
        bookRepository.Update(book);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Return DTO
        return BookDetailsLibrarianDto.From(book, copies);
    }
}
