using Library.Application.Abstractions.Identity;
using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Models;
using Library.Application.Features.Books.Common.Queries.SearchBooks;
using Library.Domain.Entities;
using Library.Domain.Enums;
using Library.Domain.ValueObjects;
using Library.Infrastructure.Extensions;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookRepository(AppDbContext dbContext, ICurrentUser currentUser) : IBookRepository
{
    public async Task<Book?> GetByIdAsync(Guid bookId, CancellationToken cancellationToken)
    {
        var bookEntity = await dbContext.Books.FindAsync(bookId, cancellationToken);
        return bookEntity?.ToDomain() ?? null;
    }

    private async Task<PagedResult<Book>> GetAllAsyncBase(
        int page,
        int pageSize,
        BookSearchParameters? bookSearchParameters,
        bool onlyPublished,
        CancellationToken cancellationToken
    )
    {
        var query = dbContext.Books.AsQueryable();

        if (onlyPublished)
        {
            query = query.Where(book => book.Status == BookStatus.Published);
        }

        if (bookSearchParameters is not null)
        {
            query = bookSearchParameters.SearchCriteria switch
            {
                SearchCriteria.Author => query.Where(book =>
                    EF.Functions.Like(book.Author, $"%{bookSearchParameters.SearchTerm}%")
                ),
                SearchCriteria.IsbnNumber => query.Where(book =>
                    EF.Functions.Like(book.IsbnNumber, $"%{bookSearchParameters.SearchTerm}%")
                ),
                SearchCriteria.Title => query.Where(book =>
                    EF.Functions.Like(book.Title, $"%{bookSearchParameters.SearchTerm}%")
                ),
                _ => query,
            };
        }

        return await query
            .OrderBy(book => book.Id)
            .Include(book => book.Copies)
            .Select(book => book.ToDomain())
            .ToPagedResultAsync(page, pageSize, cancellationToken);
    }

    public Task<PagedResult<Book>> GetAllAsync(
        int page,
        int pageSize,
        BookSearchParameters? bookSearchParameters,
        CancellationToken cancellationToken
    )
    {
        return GetAllAsyncBase(
            page,
            pageSize,
            bookSearchParameters,
            onlyPublished: false,
            cancellationToken
        );
    }

    public Task<PagedResult<Book>> GetAllPublishedAsync(
        int page,
        int pageSize,
        BookSearchParameters? bookSearchParameters,
        CancellationToken cancellationToken
    )
    {
        return GetAllAsyncBase(
            page,
            pageSize,
            bookSearchParameters,
            onlyPublished: true,
            cancellationToken
        );
    }

    public async Task<bool> ExistsIsbnNumber(
        IsbnNumber isbnNumber,
        CancellationToken cancellationToken
    )
    {
        return await dbContext
            .Books.Where(book => book.IsbnNumber == isbnNumber.Value && book.DeletedAt == null)
            .AnyAsync(cancellationToken);
    }

    public void Add(Book book)
    {
        dbContext.Books.Add(book.ToPersistence());
    }

    /// <summary>
    /// Apply changes from the domain entity to the persistence entity
    /// </summary>
    public void Update(Book book)
    {
        var bookEntity = dbContext.Books.Local.FirstOrDefault(trackedBook =>
            trackedBook.Id == book.Id
        );
        if (bookEntity == null)
            throw new InvalidOperationException("Book not tracked");

        bookEntity.UpdateFromDomain(book);
    }

    public async Task<bool> SoftDeleteAsync(Guid bookId, CancellationToken ct)
    {
        var bookEntity = await dbContext.Books.FindAsync(bookId, ct);
        if (bookEntity is null)
            return false;

        bookEntity.SoftDelete(currentUser?.UserId ?? null);
        return true;
    }
}
