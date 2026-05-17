using Entities.Models;

namespace Repositories.Contracts
{
    public interface ICartRepository : IRepositoryBase<Cart>
    {
        /// <summary>
        /// Kullanıcının sepetini ve içindeki öğeleri getirir.
        /// </summary>
        /// <param name="userId">Kullanıcı ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Kullanıcının sepeti.</returns>
        Cart? GetCartWithItems(int userId, bool trackChanges);

        /// <summary>
        /// Belirli bir kullanıcının sepetini getirir.
        /// </summary>
        /// <param name="userId">Kullanıcı ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Kullanıcının sepeti.</returns>
        Cart? GetCartByUserId(int userId, bool trackChanges);
    }
}
