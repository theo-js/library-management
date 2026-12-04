namespace Library.Domain.Exceptions;

public class BookAlreadyArchivedException(string message) : DomainException(message) { }
