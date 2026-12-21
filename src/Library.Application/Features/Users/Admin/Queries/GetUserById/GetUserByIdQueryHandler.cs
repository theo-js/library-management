using Library.Application.Abstractions.Persistence;
using Library.Application.Exceptions;
using Library.Application.Features.Users.Admin.Dtos;
using MediatR;

namespace Library.Application.Features.Users.Admin.Queries.GetUserById;

public class GetUserByIdQueryHandler(IUserRepository userRepository)
    : IRequestHandler<GetUserByIdQuery, UserDetailsResponse>
{
    public async Task<UserDetailsResponse> Handle(
        GetUserByIdQuery getUserByIdQuery,
        CancellationToken cancellationToken
    ) =>
        await userRepository.GetByIdAsync(getUserByIdQuery.UserId, cancellationToken)
        ?? throw new NotFoundException($"User with ID {getUserByIdQuery.UserId} was not found.");
}
