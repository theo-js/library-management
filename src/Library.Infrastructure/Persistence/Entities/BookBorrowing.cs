using System.ComponentModel.DataAnnotations.Schema;
using Library.Infrastructure.Persistence.Common;
using Library.Infrastructure.Persistence.Identity;

namespace Library.Infrastructure.Persistence.Entities;

[Table("BookBorrowings")]
public class BookBorrowingEntity : AuditableEntity
{
    public Guid Id { get; set; }
    public DateOnly StartedAt { get; set; }
    public DateOnly ExpectedReturnDate { get; set; }
    public DateOnly? ReturnedAt { get; set; }

    // User
    public Guid BorrowerId { get; set; }
    public UserEntity? Borrower { get; set; }

    // Book copy
    public Guid BorrowedBookCopyId { get; set; }
    public BookCopyEntity? BorrowedBookCopy { get; set; }

    // Reservation
    public Guid? ReservationId { get; set; }
    public BookReservationEntity? Reservation { get; set; }
}
