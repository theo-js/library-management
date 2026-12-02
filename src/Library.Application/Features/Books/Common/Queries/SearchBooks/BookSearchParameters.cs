namespace Library.Application.Features.Books.Common.Queries.SearchBooks;

public record class BookSearchParameters(string SearchTerm, SearchCriteria SearchCriteria);
