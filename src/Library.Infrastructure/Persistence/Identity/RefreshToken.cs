using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Infrastructure.Persistence.Identity;

[Table("RefreshTokens")]
public sealed class RefreshTokenEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public byte[] RowVersion { get; set; } = null!;
}
