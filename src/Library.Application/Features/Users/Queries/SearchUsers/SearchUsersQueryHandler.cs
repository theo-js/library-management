using Library.Application.Abstractions.Persistence;
using Library.Application.Common.Models;
using Library.Application.Features.Users.Dtos;
using MediatR;

namespace Library.Application.Features.Users.Queries.SearchUsers;

public class SearchUsersQueryHandler(IUserRepository userRepository)
    : IRequestHandler<SearchUsersQuery, PagedResult<UserListItemResponse>>
{
    public async Task<PagedResult<UserListItemResponse>> Handle(
        SearchUsersQuery query,
        CancellationToken ct
    )
    {
        var userSearchParameters =
            !string.IsNullOrEmpty(query.SearchTerm) && query.SearchCriteria is not null
                ? new UserSearchParameters(query.SearchTerm, query.SearchCriteria.Value)
                : null;

        return await userRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            userSearchParameters,
            ct
        );
    }
}
