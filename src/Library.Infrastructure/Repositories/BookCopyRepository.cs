using System;
using Library.Domain.Entities;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Repositories;

public class BookCopyRepository(AppDbContext dbContext)
{
    public async Task<BookCopy?> GetByIdAsync(Guid bookCopyId, CancellationToken cancellationToken)
    {
        var bookCopyEntity = await dbContext
            .BookCopies.AsNoTracking()
            .Where((copy) => copy.Id == bookCopyId)
            .Include(
                // W/ active borrowing
                (copy) =>
                    copy
                        .BorrowingsHistory.Where((borrowing) => borrowing.ReturnedAt == null)
                        .FirstOrDefault()
            )
            .FirstOrDefaultAsync(cancellationToken);

        if (bookCopyEntity is null)
            return null;

        var activeBorrowing = bookCopyEntity.BorrowingsHistory.SingleOrDefault();

        return bookCopyEntity.ToDomain(activeBorrowing);
    }
}
