using Entities.Models;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public interface IUserRepository : IRepositoryBase<User>
    {
        /// <summary>
        /// Belirli bir kullanıcıyı ID ile getirir.
        /// </summary>
        User? GetUserById(int userId, bool trackChanges);

        /// <summary>
        /// Tüm kullanıcıları getirir.
        /// </summary>
        IEnumerable<User> GetAll(bool trackChanges);
    }
}
