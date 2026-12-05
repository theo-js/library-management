namespace Library.Application.Exceptions;

public class UniqueConstraintViolationException(string message) : Exception(message) { }
