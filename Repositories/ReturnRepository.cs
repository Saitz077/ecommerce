using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class ReturnRepository : RepositoryBase<Return>, IReturnRepository
    {
        public ReturnRepository(RepositoryContext context) : base(context)
        {
        }

        public IEnumerable<Return> GetReturnsByOrderId(int orderId, bool trackChanges)
        {
            return FindByCondition(r => r.OrderId == orderId, trackChanges)
                .Include(r => r.Product)
                .Include(r => r.User)
                .ToList();
        }

        public Return? GetById(int returnId, bool trackChanges)
        {
            return FindByCondition(r => r.ReturnId == returnId, trackChanges)
                .Include(r => r.Product)
                .Include(r => r.User)
                .FirstOrDefault();
        }
    }
}
