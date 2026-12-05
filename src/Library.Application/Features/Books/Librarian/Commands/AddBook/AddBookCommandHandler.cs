using Library.Application.Abstractions.Persistence;
using Library.Application.Features.Books.Librarian.Dtos;
using Library.Application.Features.Books.Librarian.Exceptions;
using Library.Domain.Entities;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.AddBook;

public class AddBookCommandHandler(
    IBookRepository bookRepository,
    IUnitOfWork unitOfWork,
    AddBookCommandValidator validator
) : IRequestHandler<AddBookCommand, BookDetailsLibrarianDto>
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
        if (await bookRepository.ExistsIsbnNumber(book.IsbnNumber, ct))
            throw new IsbnNumberAlreadyExistsException();

        bookRepository.Add(book);
        await unitOfWork.SaveChangesAsync(ct);

        return BookDetailsLibrarianDto.From(book, []);
    }
}
