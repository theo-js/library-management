using Library.Domain.Enums;

namespace Library.Http.Librarian.Api.Dtos.Requests;

public record class AddBookCopyRequest(BookCopyCondition? Condition) { }
