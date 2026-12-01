using Library.Domain.Entities;

namespace Library.Domain.ValueObjects.BookCopyAvailabilityStatus;

public record class BookCopyAvailabilityStatusBorrowed(BookBorrowing ActiveBorrowing)
    : BookCopyAvailabilityStatus { }
