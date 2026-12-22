using Library.Application.Features.Users.Dtos;
using MediatR;

namespace Library.Application.Features.Users.Queries.GetUserById;

public record class GetUserByIdQuery(Guid UserId) : IRequest<UserDetailsResponse> { }
