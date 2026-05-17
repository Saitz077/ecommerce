using Entities.Models;
using System.Collections.Generic;

namespace Services.Contracts
{
    public interface IWishlistService
    {
        /// <summary>
        /// Kullanıcının favori listesindeki ürünleri getirir.
        /// </summary>
        IEnumerable<Wishlist> GetWishlistByUserId(int userId, bool trackChanges);

        /// <summary>
        /// Yeni bir favori öğesi oluşturur.
        /// </summary>
        void CreateWishlistItem(Wishlist wishlist);

        /// <summary>
        /// Var olan bir favori öğesini siler.
        /// </summary>
        void DeleteWishlistItem(Wishlist wishlist);
    }
}
