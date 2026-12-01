using Library.Domain.Entities;

namespace Library.Domain.ValueObjects.BookCopyStatus;

public record class BookCopyStatusBorrowed(BookBorrowing ActiveBorrowing) : BookCopyStatus { }
