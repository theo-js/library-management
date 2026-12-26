using MediatR;

namespace Library.Application.Features.Books.Catalog.Commands.CancelReservation;

public sealed record class CancelReservationCommand(Guid ReservationId) : IRequest { }
