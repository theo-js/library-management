using FluentValidation;

namespace Library.Application.Features.Books.Librarian.Commands.UpdateBook;

public class UpdateBookCommandValidator : AbstractValidator<UpdateBookCommand>
{
    public UpdateBookCommandValidator()
    {
        RuleFor(b => b.Title).NotEmpty();
        RuleFor(b => b.Author).NotEmpty();
        RuleFor(b => b.IsbnNumber).NotEmpty();
    }
}
