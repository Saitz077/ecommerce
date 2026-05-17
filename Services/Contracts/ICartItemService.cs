using Entities.Models;

namespace Services.Contracts
{
    public interface ICartItemService
    {
        /// <summary>
        /// Belirli bir sepete ait öğeleri getirir.
        /// </summary>
        IEnumerable<CartItem> GetItemsByCartId(int cartId, bool trackChanges);

        /// <summary>
        /// Kullanıcının tüm sepet öğelerini getirir.
        /// </summary>
        IEnumerable<CartItem> GetItemsByUserId(int userId, bool trackChanges);

        /// <summary>
        /// Yeni bir sepet öğesi ekler.
        /// </summary>
        void CreateCartItem(CartItem cartItem);

        /// <summary>
        /// Var olan bir sepet öğesini günceller.
        /// </summary>
        void UpdateCartItem(CartItem cartItem);

        /// <summary>
        /// Belirtilen sepet öğesini siler.
        /// </summary>
        void DeleteCartItem(CartItem cartItem);
    }
}
