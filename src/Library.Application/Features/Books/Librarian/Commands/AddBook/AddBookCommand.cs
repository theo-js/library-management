namespace Library.Application.Features.Books.Librarian.Commands.AddBook;

public sealed record class AddBookCommand(string Title, string Author, string IsbnNumber);
