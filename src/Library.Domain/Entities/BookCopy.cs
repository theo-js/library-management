using Library.Domain.Common;
using Library.Domain.ValueObjects.BookCopyStatus;

namespace Library.Domain.Entities;

public class BookCopy
    : Entity,
        IEntity<BookCopy, BookCopyProps, BookCopyCreationProps, BookCopyReconstitutionProps>
{
    private readonly BookBorrowing? ActiveBorrowing;

    private BookCopyStatus GetCurrentStatus()
    {
        if (ActiveBorrowing is not null)
            return new BookCopyStatusBorrowed(ActiveBorrowing);

        return new BookCopyStatusAvailable();
    }

    public BookCopyStatus CurrentStatus => GetCurrentStatus();

    private BookCopy(BookCopyProps props)
        : base(props)
    {
        ActiveBorrowing = props.ActiveBorrowing;
    }

    public static BookCopy Create(BookCopyCreationProps props) =>
        new(new() { ActiveBorrowing = null });

    public static BookCopy Reconstitute(BookCopyReconstitutionProps props) => new(props);
}

public record class BookCopyProps : IEntityProps
{
    public required BookBorrowing? ActiveBorrowing { get; set; }
}

public record class BookCopyCreationProps : IEntityCreationProps { }

public record class BookCopyReconstitutionProps : BookCopyProps, IEntityReconstitutionProps
{
    public required Guid Id { get; init; }
}
