namespace Library.Domain.Exceptions;

public class CannotSubmitReservationForBookWithPendingBorrowingException(Guid BookId)
    : DomainException($"Cannot submit reservation for book with ID {BookId}") { }
