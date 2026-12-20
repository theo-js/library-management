using Library.Infrastructure.Persistence.Identity;

namespace Library.Infrastructure.Persistence.Common;

public abstract class AuditableEntity() : IAuditableEntity
{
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
}
