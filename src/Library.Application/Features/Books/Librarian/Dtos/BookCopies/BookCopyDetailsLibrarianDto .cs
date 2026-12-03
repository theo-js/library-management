using Library.Domain.Entities;
using Library.Domain.ValueObjects.BookCopyAvailabilityStatus;

namespace Library.Application.Features.Books.Librarian.Dtos.BookCopies;

public record class BookCopyDetailsLibrarianDto(
    Guid Id,
    BookCopyAvailabilityStatus CurrentAvailabilityStatus
)
{
    public static BookCopyDetailsLibrarianDto From(BookCopy bookCopy) =>
        new(Id: bookCopy.Id, CurrentAvailabilityStatus: bookCopy.CurrentAvailabilityStatus);
};
