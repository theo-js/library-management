namespace Library.Domain.Exceptions;

public class BookAlreadyPublishedException(string message) : DomainException(message) { }
