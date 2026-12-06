using Facet;
using Library.Domain.Common;
using Library.Domain.Enums;
using Library.Domain.Exceptions;
using Library.Domain.ValueObjects;

namespace Library.Domain.Entities;

public class Book : Entity, IEntity<Book, BookProps, BookCreationProps, BookReconstitutionProps>
{
    public string Title { get; private set; }
    public IsbnNumber IsbnNumber { get; }
    public string Author { get; private set; }
    public YearOfRelease? YearOfRelease { get; private set; }
    public BookStatus Status { get; private set; }

    public void SetPublished(int copiesCount)
    {
        if (Status == BookStatus.Published)
            throw new BookAlreadyPublishedException();
        if (copiesCount <= 0)
            throw new DomainException("A book must have at least one copy before publishing.");
        Status = BookStatus.Published;
    }

    public void SetArchived()
    {
        if (Status == BookStatus.Archived)
            throw new BookAlreadyArchivedException();
        Status = BookStatus.Archived;
    }

    private Book(BookProps props)
        : base(props)
    {
        Title = props.Title;
        IsbnNumber = new(props.IsbnNumber);
        Author = props.Author;
        YearOfRelease = props.YearOfRelease is int year ? new YearOfRelease(year!) : null;
        Status = props.Status;
    }

    public static Book Create(BookCreationProps props) =>
        new(
            new BookProps()
            {
                Title = props.Title,
                IsbnNumber = props.IsbnNumber,
                Author = props.Author,
                YearOfRelease = props.YearOfRelease,
                Status = BookStatus.Draft,
            }
        );

    public static Book Reconstitute(BookReconstitutionProps props) => new(props);
}

public record class BookProps : IEntityProps
{
    public required string Title { get; init; }
    public required string IsbnNumber { get; init; }
    public required string Author { get; init; }
    public required int? YearOfRelease { get; init; }
    public required BookStatus Status { get; init; }
}

[Facet(typeof(BookProps), exclude: "Status", GenerateBackTo = false)]
public partial record class BookCreationProps : IEntityCreationProps { }

public record class BookReconstitutionProps : BookProps, IEntityReconstitutionProps
{
    public Guid Id { get; init; }
}
