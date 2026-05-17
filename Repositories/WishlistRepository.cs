using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class WishlistRepository : RepositoryBase<Wishlist>, IWishlistRepository
    {
        public WishlistRepository(RepositoryContext context) : base(context)
        {
        }

        public IEnumerable<Wishlist> GetWishlistByUserId(int userId, bool trackChanges)
        {
            return FindByCondition(w => w.UserId == userId, trackChanges)
                .Include(w => w.Product)
                .ToList();
        }
    }
}
