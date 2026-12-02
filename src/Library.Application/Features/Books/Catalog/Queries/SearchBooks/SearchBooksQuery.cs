using Library.Application.Common.Models;
using Library.Application.Features.Books.Catalog.Dtos;
using Library.Application.Features.Books.Common.Queries.SearchBooks;
using MediatR;

namespace Library.Application.Features.Books.Catalog.Queries.SearchBooks;

public sealed record class SearchBooksQuery : IRequest<PagedResult<BookListItemCatalogDto>>
{
    private const int DEFAULT_PAGE = 1;
    private const int DEFAULT_PAGE_SIZE = 10;

    public int Page { get; set; }
    public int PageSize { get; set; }

    public string? SearchTerm;
    public SearchCriteria? SearchCriteria;

    public SearchBooksQuery(
        int? page,
        int? pageSize,
        string? searchTerm,
        SearchCriteria? searchCriteria
    )
    {
        Page = page ?? DEFAULT_PAGE;
        PageSize = pageSize ?? DEFAULT_PAGE_SIZE;
        SearchTerm = searchTerm;
        SearchCriteria = searchCriteria;
    }
};
