using Library.Domain.Entities;
using Library.Infrastructure.Persistence.Identity;

namespace Library.Infrastructure.Persistence.Mappers;

public static class UserMapper
{
    public static User ToDomain(this UserEntity userEntity) =>
        User.Reconstitute(new() { Id = userEntity.Id, EmailAddress = userEntity.Email ?? "" });

    public static UserEntity ToPersistence(this User user) => new() { Id = user.Id };
}
