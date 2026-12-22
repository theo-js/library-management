using Library.Application.Common.Identity;
using Library.Application.Features.Users.Admin.Commands.SetRole;

namespace Library.Http.Identity.Api.Dtos.Requests;

public sealed record class SetUserRoleRequest(UserRole Role)
{
    public SetUserRoleCommand ToCommand(Guid userId) => new(userId, Role);
}
