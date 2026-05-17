using Entities.Models;

namespace Services.Contracts
{
    public interface ICartService
    {
        /// <summary>
        /// Kullanıcının sepetini ve içindeki öğeleri getirir.
        /// </summary>
        Cart? GetCartWithItems(int userId, bool trackChanges);

        /// <summary>
        /// Belirli bir kullanıcının sepetini getirir (öğeler dahil edilmez).
        /// </summary>
        Cart? GetCartByUserId(int userId, bool trackChanges);

        /// <summary>
        /// Yeni bir sepet oluşturur.
        /// </summary>
        void CreateCart(Cart cart);

        /// <summary>
        /// Var olan bir sepeti günceller.
        /// </summary>
        void UpdateCart(Cart cart);

        /// <summary>
        /// Belirtilen sepeti siler.
        /// </summary>
        void DeleteCart(Cart cart);
        public void UpdateCartTotalPrice(Cart cart);
    }
}
