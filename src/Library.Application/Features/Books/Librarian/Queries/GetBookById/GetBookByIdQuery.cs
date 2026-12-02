using Library.Application.Features.Books.Librarian.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Queries.GetBookById;

public sealed record class GetBookByIdQuery(Guid BookId) : IRequest<BookDetailsLibrarianDto?>;
