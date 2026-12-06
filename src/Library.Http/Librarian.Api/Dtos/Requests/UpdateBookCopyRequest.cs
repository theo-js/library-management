using Library.Domain.Enums;

namespace Library.Http.Librarian.Api.Dtos.Requests;

public record class UpdateBookCopyRequest(BookCopyCondition? Condition) { }
