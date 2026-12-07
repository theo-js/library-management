using Library.Domain.Entities;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.UpdateBook;

public record class UpdateBookCommand(
    Guid BookId,
    string Title,
    string Author,
    string IsbnNumber,
    int? YearOfRelease
) : IRequest
{
    public BookUpdateProps ToBookUpdateProps() =>
        new()
        {
            Title = Title,
            Author = Author,
            IsbnNumber = IsbnNumber,
            YearOfRelease = YearOfRelease,
        };
}
