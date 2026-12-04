using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using Library.Application.Features.Books.Librarian.Dtos;
using Library.Domain.Entities;
using Library.Domain.ValueObjects.BookCopyAvailabilityStatus;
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

        // Get book availability status
        BookCopy? currentlyAvailableCopy = copies
            .ToList()
            .Find((copy) => copy.CurrentAvailabilityStatus is BookCopyAvailabilityStatusAvailable);
        bool isBookCurrentlyAvailable = currentlyAvailableCopy is not null;

        // Return DTO
        return BookDetailsLibrarianDto.From(book, isBookCurrentlyAvailable);
    }
}
