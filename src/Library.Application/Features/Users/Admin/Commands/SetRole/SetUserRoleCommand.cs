using Library.Application.Common.Identity;
using MediatR;

namespace Library.Application.Features.Users.Admin.Commands.SetRole;

public sealed record class SetUserRoleCommand(Guid UserId, UserRole Role) : IRequest { }
