using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Linq;

namespace Repositories
{
    public class CartRepository : RepositoryBase<Cart>, ICartRepository
    {
        public CartRepository(RepositoryContext context) : base(context)
        {
        }

        /// <summary>
        /// Kullanıcının sepetini ve öğelerini getirir.
        /// </summary>
        public Cart? GetCartWithItems(int userId, bool trackChanges)
        {
            return FindByCondition(c => c.UserId == userId, trackChanges)
        .Include(c => c.CartItems) // CartItems'i dahil et
        .ThenInclude(ci => ci.Product) // CartItems içindeki Product'ı dahil et
        .FirstOrDefault();
        }

        /// <summary>
        /// Belirli bir kullanıcının sepetini getirir (öğeler dahil edilmez).
        /// </summary>
        public Cart? GetCartByUserId(int userId, bool trackChanges)
        {
            return FindByCondition(c => c.UserId == userId, trackChanges)
                .FirstOrDefault();
        }
    }
}
