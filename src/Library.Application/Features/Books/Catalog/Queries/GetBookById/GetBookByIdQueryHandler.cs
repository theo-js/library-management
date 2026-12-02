using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Interfaces;
using Library.Application.Features.Books.Catalog.Dtos;
using Library.Domain.Entities;
using Library.Domain.ValueObjects.BookCopyAvailabilityStatus;

namespace Library.Application.Features.Books.Catalog.Queries.GetBookById;

public class GetBookByIdQueryHandler(
    IBookRepository bookRepository,
    IBookCopyRepository bookCopyRepository
) : IQueryHandler<GetBookByIdQuery, BookDetailsCatalogDto?>
{
    public async Task<BookDetailsCatalogDto?> Handle(GetBookByIdQuery query, CancellationToken ct)
    {
        var book = await bookRepository.GetByIdAsync(query.BookId, ct);
        if (book is null)
            return null;

        var copies = await bookCopyRepository.GetByBookIdAsync(query.BookId, ct);
        BookCopy? currentlyAvailableCopy = copies
            .ToList()
            .Find((copy) => copy.CurrentAvailabilityStatus is BookCopyAvailabilityStatusAvailable);
        bool isBookCurrentlyAvailable = currentlyAvailableCopy is not null;

        return BookDetailsCatalogDto.From(book, isBookCurrentlyAvailable);
    }
}
