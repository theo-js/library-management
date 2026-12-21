using Library.Application.Features.Users.Admin.Dtos;
using MediatR;

namespace Library.Application.Features.Users.Admin.Queries.GetUserById;

public record class GetUserByIdQuery(Guid UserId) : IRequest<UserDetailsResponse> { }
