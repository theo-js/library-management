using Library.Infrastructure.Persistence.Entities;

namespace Library.Infrastructure.Persistence.Common;

public abstract class SoftDeletableEntity() : AuditableEntity, ISoftDeletableEntity
{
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
