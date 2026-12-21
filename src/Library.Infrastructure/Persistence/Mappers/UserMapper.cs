using Library.Application.Abstractions.Persistence;
using Library.Application.Features.Users.Admin.Commands.EditUser;
using Library.Infrastructure.Persistence.Identity;

namespace Library.Infrastructure.Persistence.Mappers;

public static class UserMapper
{
    public static void UpdateFromEditData(this UserEntity userEntity, EditUserData editData)
    {
        userEntity.FirstName = editData.FirstName;
        userEntity.LastName = editData.LastName;
        userEntity.UserName = $"{editData.FirstName}{editData.LastName}";
        userEntity.PhoneNumber = editData.PhoneNumber;
    }
}
