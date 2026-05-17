using Entities.Models;

namespace Repositories.Contracts
{
    public interface ICartItemRepository : IRepositoryBase<CartItem>
    {
        /// <summary>
        /// Belirli bir sepete ait öğeleri getirir.
        /// </summary>
        /// <param name="cartId">Sepet ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Sepet öğeleri listesi.</returns>
        IEnumerable<CartItem> GetItemsByCartId(int cartId, bool trackChanges);

        /// <summary>
        /// Kullanıcı ID'sine göre sepet öğelerini getirir.
        /// </summary>
        /// <param name="userId">Kullanıcı ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Sepet öğeleri listesi.</returns>
        IEnumerable<CartItem> GetItemsByUserId(int userId, bool trackChanges);
    }
}
