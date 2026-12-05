namespace Library.Domain.Exceptions;

public class BookAlreadyPublishedException()
    : DomainException("This book is already published.") { }
