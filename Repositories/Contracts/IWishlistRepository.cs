using Entities.Models;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public interface IWishlistRepository : IRepositoryBase<Wishlist>
    {
        /// <summary>
        /// Kullanıcının favori listesi öğelerini getirir.
        /// </summary>
        IEnumerable<Wishlist> GetWishlistByUserId(int userId, bool trackChanges);
    }
}
