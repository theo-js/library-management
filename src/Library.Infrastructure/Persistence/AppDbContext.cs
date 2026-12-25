using Library.Application.Abstractions.Identity;
using Library.Infrastructure.Persistence.Common;
using Library.Infrastructure.Persistence.Entities;
using Library.Infrastructure.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUser currentUser)
    : IdentityDbContext<UserEntity, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<BookEntity> Books => Set<BookEntity>();
    public DbSet<BookCopyEntity> BookCopies => Set<BookCopyEntity>();
    public DbSet<BookBorrowingEntity> BookBorrowings => Set<BookBorrowingEntity>();
    public DbSet<BookReservationEntity> BookReservations => Set<BookReservationEntity>();

    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    private void UpdateAuditProperties()
    {
        Guid? currentUserId = currentUser?.UserId ?? null;
        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.SetCreated(currentUserId);
                    break;

                case EntityState.Modified:
                    entry.Entity.SetUpdated(currentUserId);
                    break;
            }
        }
    }

    public override int SaveChanges()
    {
        UpdateAuditProperties();

        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateAuditProperties();

        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Convert enums to string
        configurationBuilder.Properties<Enum>().HaveConversion<string>();

        base.ConfigureConventions(configurationBuilder);
    }
}
