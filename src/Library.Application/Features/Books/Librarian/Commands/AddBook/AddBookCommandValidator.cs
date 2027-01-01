using FluentValidation;

namespace Library.Application.Features.Books.Librarian.Commands.AddBook;

public class AddBookCommandValidator : AbstractValidator<AddBookCommand>
{
    public AddBookCommandValidator()
    {
        RuleFor(b => b.Title).NotEmpty();
        RuleFor(b => b.Author).NotEmpty();
        RuleFor(b => b.Description).MaximumLength(1500);
        RuleFor(b => b.IsbnNumber).NotEmpty();
    }
}
