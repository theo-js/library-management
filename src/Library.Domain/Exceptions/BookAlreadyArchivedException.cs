namespace Library.Domain.Exceptions;

public class BookAlreadyArchivedException() : DomainException("This book is already archived.") { }
