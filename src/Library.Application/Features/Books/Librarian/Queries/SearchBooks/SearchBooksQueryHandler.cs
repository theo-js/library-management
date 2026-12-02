using FluentValidation;
using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Interfaces;
using Library.Application.Common.Models;
using Library.Application.Features.Books.Common.Queries.SearchBooks;
using Library.Application.Features.Books.Librarian.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Queries.SearchBooks;

public class SearchBooksQueryHandler(
    SearchBooksQueryValidator validator,
    IBookRepository bookRepository
) : IRequestHandler<SearchBooksQuery, PagedResult<BookListItemLibrarianDto>>
{
    public async Task<PagedResult<BookListItemLibrarianDto>> Handle(
        SearchBooksQuery query,
        CancellationToken ct
    )
    {
        await validator.ValidateAndThrowAsync(query, cancellationToken: ct);

        var bookSearchParameters =
            !string.IsNullOrEmpty(query.SearchTerm) && query.SearchCriteria is not null
                ? new BookSearchParameters(query.SearchTerm, query.SearchCriteria.Value)
                : null;

        var pagedResult = await bookRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            bookSearchParameters,
            ct
        );

        return pagedResult.Map(b => BookListItemLibrarianDto.From(b));
    }
}
