using System;
using Library.Application.Abstractions.Identity;
using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using Library.Domain.Entities;
using MediatR;

namespace Library.Application.Features.Books.Catalog.Commands.CancelReservation;

public class CancelReservationCommandHandler(
    TimeProvider timeProvider,
    ICurrentUser currentUser,
    IBookReservationRepository bookReservationRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<CancelReservationCommand>
{
    public async Task Handle(CancelReservationCommand command, CancellationToken ct)
    {
        BookReservation reservation =
            await bookReservationRepository.GetByIdAsync(command.ReservationId, ct)
            ?? throw new NotFoundException(
                $"Reservation with ID {command.ReservationId} was not found."
            );

        // Stop catalog user from cancelling someone else's reservation
        if (currentUser.UserId == null || currentUser.UserId != reservation.RequesterId)
            throw new ForbiddenException($"You cannot cancel someone else's reservation.");

        DateTime now = timeProvider.GetUtcNow().UtcDateTime;
        reservation.Cancel((Guid)currentUser.UserId!, now);

        bookReservationRepository.Update(reservation);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
