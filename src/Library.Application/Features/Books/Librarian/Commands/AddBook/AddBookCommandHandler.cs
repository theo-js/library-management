using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using Library.Application.Features.Books.Librarian.Dtos;
using Library.Domain.Entities;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.AddBook;

public class AddBookCommandHandler(IBookRepository bookRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<AddBookCommand, BookDetailsLibrarianDto>
{
    public async Task<BookDetailsLibrarianDto> Handle(AddBookCommand command, CancellationToken ct)
    {
        Book book = Book.Create(
            new()
            {
                Author = command.Author,
                Title = command.Title,
                Description = command.Description,
                IsbnNumber = command.IsbnNumber,
                YearOfRelease = command.YearOfRelease,
            }
        );
        if (await bookRepository.ExistsIsbnNumber(book.IsbnNumber, ct))
            throw new UniqueConstraintViolationException(
                "A book already exists with this ISBN number."
            );

        bookRepository.Add(book);
        await unitOfWork.SaveChangesAsync(ct);

        return BookDetailsLibrarianDto.From(book, []);
    }
}
