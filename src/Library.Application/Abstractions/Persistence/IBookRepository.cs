using Library.Application.Common.Models;
using Library.Application.Features.Books.Common.Queries.SearchBooks;
using Library.Domain.Entities;
using Library.Domain.ValueObjects;

namespace Library.Application.Abstractions.Persistence;

public interface IBookRepository
{
    public Task<PagedResult<Book>> GetAllAsync(
        int page,
        int pageSize,
        BookSearchParameters? bookSearchParameters,
        CancellationToken cancellationToken
    );
    public Task<PagedResult<Book>> GetAllPublishedAsync(
        int page,
        int pageSize,
        BookSearchParameters? bookSearchParameters,
        CancellationToken cancellationToken
    );
    public Task<bool> ExistsIsbnNumber(IsbnNumber number, CancellationToken cancellationToken);
    public Task<Book?> GetByIdAsync(Guid BookId, CancellationToken cancellationToken);
    public void Add(Book book);
    public void Update(Book book);
    public Task<bool> SoftDeleteAsync(Guid bookId, CancellationToken cancellationToken);
}
