using System.ComponentModel.DataAnnotations.Schema;
using Library.Infrastructure.Persistence.Common;
using Library.Infrastructure.Persistence.Entities;
using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Persistence.Identity;

[Table("Users")]
public class UserEntity() : IdentityUser<Guid>, ISoftDeletableEntity // We need to use an interface since C# does not support multiple inheritance
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public ICollection<BookBorrowingEntity> BorrowedBooks { get; set; } = [];
    public ICollection<BookReservationEntity> RequestedBookReservations { get; set; } = [];
    public ICollection<BookReservationEntity> CancelledBookReservations { get; set; } = [];
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public UserEntity? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }
    public UserEntity? UpdatedBy { get; set; }

    public void SetCreated(Guid? currentUserId)
    {
        CreatedByUserId = currentUserId;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetUpdated(Guid? currentUserId)
    {
        UpdatedByUserId = currentUserId;
        UpdatedAt = DateTime.UtcNow;
    }

    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
    public UserEntity? DeletedBy { get; set; }

    public void SoftDelete(Guid? currentUserId)
    {
        DeletedAt = DateTime.UtcNow;
        DeletedByUserId = currentUserId;
    }

    public void Restore()
    {
        DeletedAt = null;
        DeletedByUserId = null;
    }
}
