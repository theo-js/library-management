using System;
using Library.Domain.Entities;

namespace Library.Application.Abstractions.Persistence;

public interface IBookCopyRepository
{
    public Task<BookCopy?> GetByIdAsync(Guid bookCopyId, CancellationToken cancellationToken);

    public Task<IReadOnlyCollection<BookCopy>> GetByBookIdAsync(
        Guid bookId,
        CancellationToken cancellationToken
    );

    public Task<BookCopy?> GetBookFirstAvailableCopy(
        Guid bookId,
        CancellationToken cancellationToken
    );

    public Task<BookCopy?> GetBookCopyWithLowestDemandAsync(
        Guid bookId,
        CancellationToken cancellationToken
    );

    public void AddToBook(BookCopy bookCopy, Guid bookId);
    public void Update(BookCopy bookCopy);
}
