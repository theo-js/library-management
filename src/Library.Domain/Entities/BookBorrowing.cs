using Library.Domain.Common;
using Library.Domain.ValueObjects;

namespace Library.Domain.Entities;

public class BookBorrowing(BookBorrowingProps props)
    : Entity(props),
        IEntity<
            BookBorrowing,
            BookBorrowingProps,
            BookBorrowingCreationProps,
            BookBorrowingReconstitutionProps
        >
{
    public DateRange BorrowingPeriod { get; private set; } =
        new(props.StartedAt, props.ExpectedReturnDate);

    public DateOnly? ReturnedAt { get; private set; } = props.ReturnedAt;

    private void SetReturned(DateOnly nextReturnedAt)
    {
        if (nextReturnedAt < BorrowingPeriod.Start)
            throw new ArgumentException(
                "Cannot return a book before its borrowing period has even started"
            );

        ReturnedAt = nextReturnedAt;
    }

    // public bool IsBorrowingPeriodActive =>
    //     BorrowingPeriod.Contains(DateOnly.FromDateTime(DateTime.UtcNow));

    public static BookBorrowing Create(BookBorrowingCreationProps props) => new(props);

    public static BookBorrowing Reconstitute(BookBorrowingReconstitutionProps props) => new(props);
}

public record class BookBorrowingProps : IEntityProps
{
    public required DateOnly StartedAt { get; init; }
    public required DateOnly ExpectedReturnDate { get; init; }
    public required DateOnly? ReturnedAt { get; init; }
}

public record class BookBorrowingCreationProps : BookBorrowingProps, IEntityCreationProps { }

public record class BookBorrowingReconstitutionProps
    : BookBorrowingProps,
        IEntityReconstitutionProps
{
    public required Guid Id { get; init; }
}
