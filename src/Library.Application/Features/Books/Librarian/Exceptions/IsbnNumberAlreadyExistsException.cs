namespace Library.Application.Features.Books.Librarian.Exceptions;

public class IsbnNumberAlreadyExistsException()
    : Exception(message: "A book already exists with this ISBN number.") { }
