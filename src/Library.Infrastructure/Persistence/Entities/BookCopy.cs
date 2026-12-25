using System.ComponentModel.DataAnnotations.Schema;
using Library.Domain.Enums;
using Library.Infrastructure.Persistence.Common;

namespace Library.Infrastructure.Persistence.Entities;

[Table("BookCopies")]
public class BookCopyEntity : SoftDeletableEntity
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public BookCopyCondition? Condition { get; set; }

    public BookEntity? Book { get; set; }
    public ICollection<BookBorrowingEntity> BorrowingsHistory { get; set; } = [];
    public ICollection<BookReservationEntity> ReservationsHistory { get; set; } = [];
}
