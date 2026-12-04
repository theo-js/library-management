using System.Text.Json.Serialization;

namespace Library.Domain.ValueObjects.BookCopyAvailabilityStatus;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "availabilityType")]
[JsonDerivedType(typeof(BookCopyAvailabilityStatusAvailable), "Available")]
[JsonDerivedType(typeof(BookCopyAvailabilityStatusBorrowed), "Borrowed")]
public abstract record class BookCopyAvailabilityStatus { }
