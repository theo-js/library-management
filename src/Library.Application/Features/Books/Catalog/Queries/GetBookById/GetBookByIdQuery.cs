using Library.Application.Features.Books.Catalog.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Catalog.Queries.GetBookById;

public sealed record class GetBookByIdQuery(Guid BookId) : IRequest<BookDetailsCatalogDto?>;
