namespace Library.Domain.Exceptions;

public class CannotSubmitReservationForBookWithPendingReservationException(Guid BookId)
    : DomainException($"Cannot submit reservation for book with ID {BookId}") { }
