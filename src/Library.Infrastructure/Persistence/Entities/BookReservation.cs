using System.ComponentModel.DataAnnotations.Schema;
using Library.Infrastructure.Persistence.Identity;

namespace Library.Infrastructure.Persistence.Entities;

[Table("BookReservations")]
public class BookReservationEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime RequestedAt { get; set; }
    public Guid RequesterId { get; set; }
    public UserEntity? Requester { get; set; }

    public DateTime? CancelledAt { get; set; }
    public Guid? CancellerId { get; set; }
    public UserEntity? Canceller { get; set; }

    public DateTime? ReadyForPickupAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public DateTime? FulfilledAt { get; set; }
    public BookBorrowingEntity? FulfilledByBorrowing { get; set; }

    public Guid BookCopyId { get; set; }
    public BookCopyEntity? BookCopy { get; set; }
}
