using Facet;
using Library.Domain.Common;
using Library.Domain.Enums;

namespace Library.Domain.Entities;

public record class BookCopyProps : IEntityProps
{
    public required BookBorrowing? ActiveBorrowing { get; set; }
    public required BookCopyCondition? Condition { get; set; }
}

[Facet(typeof(BookCopyProps), exclude: "ActiveBorrowing")]
public partial class BookCopyCreationProps : IEntityCreationProps { }

[Facet(typeof(BookCopyProps), exclude: "ActiveBorrowing")]
public partial class BookCopyUpdateProps : IEntityCreationProps { }

public record class BookCopyReconstitutionProps : BookCopyProps, IEntityReconstitutionProps
{
    public required Guid Id { get; init; }
}
