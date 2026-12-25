using Library.Domain.Enums;

namespace Library.Application.Features.Books.Catalog.Commands.SubmitReservation;

public sealed record SubmitReservationResponse(
    Guid ReservationId,
    Guid BookId,
    DateTime RequestedAt,
    BookReservationStatus Status
);
