using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Interfaces;
using Library.Application.Features.Books.Librarian.Dtos;
using Library.Domain.Entities;

namespace Library.Application.Features.Books.Librarian.Commands.AddBook;

public class AddBookCommandHandler(
    IBookRepository bookRepository,
    IUnitOfWork unitOfWork,
    AddBookCommandValidator validator
) : ICommandHandler<AddBookCommand, BookDetailsLibrarianDto>
{
    public async Task<BookDetailsLibrarianDto> Handle(AddBookCommand command, CancellationToken ct)
    {
        await validator.ValidateAsync(command, ct);

        Book book = Book.Create(
            new()
            {
                Author = command.Author,
                Title = command.Title,
                IsbnNumber = command.IsbnNumber,
            }
        );
        bookRepository.Add(book);
        await unitOfWork.SaveChangesAsync(ct);

        return BookDetailsLibrarianDto.From(book, false);
    }
}
