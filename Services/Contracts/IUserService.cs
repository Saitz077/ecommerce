using Entities.DTOs;
using Entities.Models;
using System.Collections.Generic;

namespace Services.Contracts
{
    public interface IUserService
    {
        /// <summary>
        /// Tüm kullanıcıları getirir.
        /// </summary>
        IEnumerable<User> GetAllUsers(bool trackChanges);

        /// <summary>
        /// Belirli bir kullanıcıyı ID ile getirir.
        /// </summary>
        User? GetUserById(int userId, bool trackChanges);

        IEnumerable<string> GetUserRoles(User user);

        void ResetPassword(ResetPasswordDto resetPasswordDto);

        /// <summary>
        /// Yeni bir kullanıcı oluşturur.
        /// </summary>
        void CreateUser(UserDtoForCreation userDto, string roleName);

        /// <summary>
        /// Var olan bir kullanıcıyı günceller.
        /// </summary>
        void UpdateUser(int userId,UserDtoForUpdate userDto);

        /// <summary>
        /// Belirtilen kullanıcıyı siler.
        /// </summary>
        void DeleteUser(User user);
    }
}
