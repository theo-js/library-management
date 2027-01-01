using Facet;
using Library.Domain.Common;
using Library.Domain.Enums;

namespace Library.Domain.Entities;

public record class BookProps : IEntityProps
{
    public required string Title { get; init; }
    public required string IsbnNumber { get; init; }
    public required string Author { get; init; }
    public required string? Description { get; init; }
    public required int? YearOfRelease { get; init; }
    public required BookStatus Status { get; init; }
}

[Facet(typeof(BookProps), exclude: "Status", GenerateBackTo = false)]
public partial record class BookCreationProps : IEntityCreationProps { }

public record class BookReconstitutionProps : BookProps, IEntityReconstitutionProps
{
    public Guid Id { get; init; }
}

[Facet(typeof(BookProps), exclude: "Status", GenerateBackTo = false)]
public partial record class BookUpdateProps { }
