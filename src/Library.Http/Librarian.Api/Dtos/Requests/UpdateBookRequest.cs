using Library.Application.Features.Books.Librarian.Commands.UpdateBook;

namespace Library.Http.Librarian.Api.Dtos.Requests;

public record class UpdateBookRequest(
    string Title,
    string Author,
    string? Description,
    string IsbnNumber,
    int? YearOfRelease
)
{
    public UpdateBookCommand ToCommand(Guid bookId) =>
        new(bookId, Title, Author, Description, IsbnNumber, YearOfRelease);
}
