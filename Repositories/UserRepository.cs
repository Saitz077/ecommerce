using Entities.Models;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        public UserRepository(RepositoryContext context) : base(context)
        {
        }

        public User? GetUserById(int userId, bool trackChanges)
        {
            return FindByCondition(u => u.Id == userId, trackChanges)
                .FirstOrDefault();
        }

        public IEnumerable<User> GetAll(bool trackChanges)
        {
            return FindAll(trackChanges)
                .OrderBy(u => u.Name)
                .ToList();
        }
    }
}
