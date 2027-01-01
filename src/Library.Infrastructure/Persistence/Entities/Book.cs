using System.ComponentModel.DataAnnotations.Schema;
using Library.Domain.Enums;
using Library.Infrastructure.Persistence.Common;

namespace Library.Infrastructure.Persistence.Entities;

[Table("Book")]
public class BookEntity : SoftDeletableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IsbnNumber { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int? YearOfRelease { get; set; }
    public BookStatus Status { get; set; }

    public ICollection<BookCopyEntity> Copies { get; set; } = [];
}
