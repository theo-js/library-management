using System;
using Library.Application.Features.Books.Librarian.Dtos;
using MediatR;

namespace Library.Application.Features.Books.Librarian.Commands.PublishBook;

public record class PublishBookCommand(Guid BookId) : IRequest<BookDetailsLibrarianDto> { }
