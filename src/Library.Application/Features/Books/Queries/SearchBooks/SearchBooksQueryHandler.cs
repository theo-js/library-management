using FluentValidation;
using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Interfaces;
using Library.Application.Common.Models;
using Library.Application.Features.Books.Dtos;

namespace Library.Application.Features.Books.Queries.SearchBooks;

public class SearchBooksQueryHandler(
    SearchBooksQueryValidator validator,
    IBookRepository bookRepository
) : IQueryHandler<SearchBooksQuery, PagedResult<BookListItemDto>>
{
    public async Task<PagedResult<BookListItemDto>> Handle(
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

        return pagedResult.Map(b => BookListItemDto.From(b));
    }
}
