using Library.Domain.Common;
using Library.Domain.ValueObjects;
using Library.Domain.ValueObjects.BookCopyAvailabilityStatus;

namespace Library.Domain.Entities;

public class Book : Entity, IEntity<Book, BookProps, BookCreationProps, BookReconstitutionProps>
{
    public string Title { get; private set; }
    public IsbnNumber IsbnNumber { get; }
    public string Author { get; private set; }

    private Book(BookProps props)
        : base(props)
    {
        Title = props.Title;
        IsbnNumber = new(props.IsbnNumber);
        Author = props.Author;
    }

    public static Book Create(BookCreationProps props) => new(props);

    public static Book Reconstitute(BookReconstitutionProps props) => new(props);
}

public record class BookProps : IEntityProps
{
    public required string Title { get; init; }
    public required string IsbnNumber { get; init; }
    public required string Author { get; init; }

    public List<BookCopy>? Copies { get; init; }
}

public record class BookCreationProps : BookProps, IEntityCreationProps { }

public record class BookReconstitutionProps : BookProps, IEntityReconstitutionProps
{
    public Guid Id { get; init; }
}
