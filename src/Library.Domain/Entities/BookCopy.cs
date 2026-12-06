using Facet;
using Library.Domain.Common;
using Library.Domain.Enums;
using Library.Domain.ValueObjects.BookCopyAvailabilityStatus;

namespace Library.Domain.Entities;

public class BookCopy
    : Entity,
        IEntity<BookCopy, BookCopyProps, BookCopyCreationProps, BookCopyReconstitutionProps>
{
    public BookCopyCondition? Condition { get; private set; }
    private readonly BookBorrowing? ActiveBorrowing;

    private BookCopyAvailabilityStatus GetCurrentAvailabilityStatus()
    {
        if (ActiveBorrowing is not null)
            return new BookCopyAvailabilityStatusBorrowed(ActiveBorrowing);

        return new BookCopyAvailabilityStatusAvailable();
    }

    public BookCopyAvailabilityStatus CurrentAvailabilityStatus => GetCurrentAvailabilityStatus();

    private BookCopy(BookCopyProps props)
        : base(props)
    {
        ActiveBorrowing = props.ActiveBorrowing;
        Condition = props.Condition;
    }

    public static BookCopy Create(BookCopyCreationProps props) =>
        // Enforce creation w/o active borrowing
        new(new() { ActiveBorrowing = null, Condition = props.Condition });

    public static BookCopy Reconstitute(BookCopyReconstitutionProps props) => new(props);
}

public record class BookCopyProps : IEntityProps
{
    public required BookBorrowing? ActiveBorrowing { get; set; }
    public required BookCopyCondition? Condition { get; set; }
}

[Facet(typeof(BookCopyProps), exclude: "ActiveBorrowing")]
public partial class BookCopyCreationProps : IEntityCreationProps { }

public record class BookCopyReconstitutionProps : BookCopyProps, IEntityReconstitutionProps
{
    public required Guid Id { get; init; }
}
