using System.IO.Pipelines;

namespace Library.Application.Abstractions.Identity;

public interface IIdentityService
{
    Task<Guid> CreateUserAsync(string FirstName, string LastName, string Email, string Password);
}
