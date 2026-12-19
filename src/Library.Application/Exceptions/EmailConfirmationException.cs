namespace Library.Application.Exceptions;

public sealed class EmailConfirmationException(string message) : Exception(message) { }
