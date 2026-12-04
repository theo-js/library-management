using Library.Application.Abstractions.Persistence;
using Library.Application.Features.Books.Librarian.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Queries.GetBookById;

public class GetBookByIdQueryHandler(
    IBookRepository bookRepository,
    IBookCopyRepository bookCopyRepository
) : IRequestHandler<GetBookByIdQuery, BookDetailsLibrarianDto?>
{
    public async Task<BookDetailsLibrarianDto?> Handle(GetBookByIdQuery query, CancellationToken ct)
    {
        var book = await bookRepository.GetByIdAsync(query.BookId, ct);
        if (book is null)
            return null;

        var copies = await bookCopyRepository.GetByBookIdAsync(query.BookId, ct);
        return BookDetailsLibrarianDto.From(book, copies);
    }
}
