using Library.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Infrastructure.Persistence.Configurations;

public class BookReservationConfiguration : IEntityTypeConfiguration<BookReservationEntity>
{
    public void Configure(EntityTypeBuilder<BookReservationEntity> builder)
    {
        builder.HasKey(bc => bc.Id);

        builder
            .HasOne(br => br.BookCopy)
            .WithMany(bc => bc.ReservationsHistory)
            .HasForeignKey(br => br.BookCopyId)
            .IsRequired();

        builder
            .HasOne(br => br.Requester)
            .WithMany(u => u.RequestedBookReservations)
            .HasForeignKey(br => br.RequesterId)
            .IsRequired();

        builder
            .HasOne(br => br.Canceller)
            .WithMany(u => u.CancelledBookReservations)
            .HasForeignKey(br => br.CancellerId)
            .IsRequired(false);
    }
}
