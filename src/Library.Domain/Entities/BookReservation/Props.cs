using Facet;
using Library.Domain.Common;

namespace Library.Domain.Entities;

public record class BookReservationProps : IEntityProps
{
    public required Guid BookCopyId { get; set; }

    public required DateTime RequestedAt { get; set; }
    public required Guid RequesterId { get; set; }

    public required DateTime? CancelledAt { get; set; }
    public required Guid? CancellerId { get; set; }

    public required DateTime? ReadyForPickupAt { get; set; }
    public required DateTime? FulfilledAt { get; set; }
    public required DateTime? ExpiresAt { get; set; }
}

[Facet(
    typeof(BookReservationProps),
    exclude: [
        "RequestedAt",
        "CancelledAt",
        "CancellerId",
        "ReadyForPickupAt",
        "FulfilledAt",
        "ExpiresAt",
    ],
    PreserveRequiredProperties = true
)]
public partial class BookReservationCreationProps : IEntityCreationProps { }

public record class BookReservationReconstitutionProps
    : BookReservationProps,
        IEntityReconstitutionProps
{
    public required Guid Id { get; init; }
}
