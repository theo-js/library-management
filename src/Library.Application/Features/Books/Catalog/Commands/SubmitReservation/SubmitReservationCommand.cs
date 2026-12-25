using MediatR;

namespace Library.Application.Features.Books.Catalog.Commands.SubmitReservation;

public sealed record class SubmitReservationCommand(Guid BookId, Guid RequesterId)
    : IRequest<SubmitReservationResponse> { }
