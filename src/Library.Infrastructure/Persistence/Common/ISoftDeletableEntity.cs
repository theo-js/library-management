using Library.Infrastructure.Persistence.Entities;

namespace Library.Infrastructure.Persistence.Common;

public interface ISoftDeletableEntity : IAuditableEntity
{
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedByUserId { get; set; }
    public UserEntity? DeletedBy { get; set; }

    public void SoftDelete(Guid? currentUserId);

    public void Restore();
}
