using Entities.Models;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public interface IProductVariationRepository : IRepositoryBase<ProductVariation>
    {
        /// <summary>
        /// Belirli bir ürüne ait tüm varyasyonları getirir.
        /// </summary>
        /// <param name="productId">Ürün ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ürün varyasyonları listesi.</returns>
        IEnumerable<ProductVariation> GetVariationsByProductId(int productId, bool trackChanges);

        /// <summary>
        /// Belirli bir varyasyonu ID ile getirir.
        /// </summary>
        /// <param name="variationId">Varyasyon ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ürün varyasyonu.</returns>
        ProductVariation? GetVariationById(int variationId, bool trackChanges);
    }
}
