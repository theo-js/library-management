using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using Library.Domain.Entities;
using Library.Domain.Exceptions;
using MediatR;

namespace Library.Application.Features.Books.Catalog.Commands.SubmitReservation;

public class SubmitReservationCommandHandler(
    TimeProvider timeProvider,
    IBookReservationRepository bookReservationRepository,
    IBookBorrowingRepository bookBorrowingRepository,
    IBookCopyRepository bookCopyRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<SubmitReservationCommand, SubmitReservationResponse>
{
    public async Task<SubmitReservationResponse> Handle(
        SubmitReservationCommand command,
        CancellationToken ct
    )
    {
        // Check if not already reserved or borrowed
        if (
            await bookReservationRepository.HasUserPendingReservationForBook(
                command.RequesterId,
                command.BookId,
                ct
            )
        )
            throw new CannotSubmitReservationForBookWithPendingReservationException(command.BookId);

        if (
            await bookBorrowingRepository.HasUserPendingBorrowingForBook(
                command.RequesterId,
                command.BookId,
                ct
            )
        )
            throw new CannotSubmitReservationForBookWithPendingBorrowingException(command.BookId);

        // Find copy w/ lowest demand
        var copy =
            await bookCopyRepository.GetBookCopyWithLowestDemandAsync(command.BookId, ct)
            ?? throw new NotFoundException(
                $"Book with ID {command.BookId} does not currently have any copy to borrow."
            );

        // Create reservation
        BookReservation reservation = BookReservation.Create(
            new BookReservationCreationProps()
            {
                BookCopyId = copy.Id,
                RequesterId = command.RequesterId,
            }
        );
        bookReservationRepository.Add(reservation);

        await unitOfWork.SaveChangesAsync(ct);

        return new SubmitReservationResponse(
            reservation.Id,
            command.BookId,
            reservation.RequestedAt,
            reservation.GetStatus(timeProvider.GetUtcNow().UtcDateTime)
        );
    }
}
