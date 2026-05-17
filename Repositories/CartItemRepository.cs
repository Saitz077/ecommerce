using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class CartItemRepository : RepositoryBase<CartItem>, ICartItemRepository
    {
        public CartItemRepository(RepositoryContext context) : base(context)
        {
        }

        /// <summary>
        /// Belirli bir sepete ait öğeleri getirir.
        /// </summary>
        public IEnumerable<CartItem> GetItemsByCartId(int cartId, bool trackChanges)
        {
             return FindByCondition(ci => ci.CartId == cartId, trackChanges)
        .Include(ci => ci.Product) // Ürün bilgilerini dahil et
        .ToList();
        }

        /// <summary>
        /// Kullanıcının tüm sepet öğelerini getirir.
        /// </summary>
        public IEnumerable<CartItem> GetItemsByUserId(int userId, bool trackChanges)
        {
            return FindByCondition(ci => ci.Cart.UserId == userId, trackChanges)
                .Include(ci => ci.Product) // Ürün bilgilerini dahil et
                .ToList();
        }
    }
}
