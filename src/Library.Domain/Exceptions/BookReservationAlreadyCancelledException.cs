namespace Library.Domain.Exceptions;

public class BookReservationAlreadyCancelledException()
    : DomainException("You cannot cancel an already cancelled book reservation.") { }
