using Library.Application.Features.Books.Librarian.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.AddBook;

public sealed record class AddBookCommand(
    string Title,
    string Author,
    string? Description,
    string IsbnNumber,
    int? YearOfRelease
) : IRequest<BookDetailsLibrarianDto>;
