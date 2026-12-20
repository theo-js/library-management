using Library.Infrastructure.Persistence.Entities;

namespace Library.Infrastructure.Persistence.Common;

public interface IAuditableEntity
{
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public UserEntity? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }
    public UserEntity? UpdatedBy { get; set; }

    public void SetCreated(Guid? currentUserId);

    public void SetUpdated(Guid? currentUserId);
}
