using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Persistence.Identity;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshTokenEntity>
{
    public void Configure(EntityTypeBuilder<RefreshTokenEntity> builder)
    {
        builder.HasKey(rt => rt.Id);

        builder.HasIndex(rt => rt.TokenHash).IsUnique();

        builder.Property(rt => rt.TokenHash).HasMaxLength(64).IsRequired();

        builder.Property(rt => rt.RowVersion).IsRowVersion();
    }
}
