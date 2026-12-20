using Library.Application.Common.Models;
using Library.Application.Features.Users.Admin.Dtos;
using MediatR;

namespace Library.Application.Features.Users.Admin.Queries.SearchUsers;

public sealed record class SearchUsersQuery : IRequest<PagedResult<UserListItemResponse>>
{
    private const int DEFAULT_PAGE = 1;
    private const int DEFAULT_PAGE_SIZE = 10;

    public int Page { get; set; }
    public int PageSize { get; set; }

    public string? SearchTerm;
    public UserSearchCriteria? SearchCriteria;

    public SearchUsersQuery(
        int? page,
        int? pageSize,
        string? searchTerm,
        UserSearchCriteria? searchCriteria
    )
    {
        Page = page ?? DEFAULT_PAGE;
        PageSize = pageSize ?? DEFAULT_PAGE_SIZE;
        SearchTerm = searchTerm;
        SearchCriteria = searchCriteria;
    }
};
