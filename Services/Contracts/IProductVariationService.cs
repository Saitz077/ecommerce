using Entities.Models;
using System.Collections.Generic;

namespace Services.Contracts
{
    public interface IProductVariationService
    {
        /// <summary>
        /// Belirli bir ürüne ait tüm varyasyonları getirir.
        /// </summary>
        IEnumerable<ProductVariation> GetVariationsByProductId(int productId, bool trackChanges);

        /// <summary>
        /// Belirli bir varyasyonu ID ile getirir.
        /// </summary>
        ProductVariation? GetVariationById(int variationId, bool trackChanges);

        /// <summary>
        /// Yeni bir varyasyon oluşturur.
        /// </summary>
        void CreateVariation(ProductVariation productVariation);

        /// <summary>
        /// Var olan bir varyasyonu günceller.
        /// </summary>
        void UpdateVariation(ProductVariation productVariation);

        /// <summary>
        /// Belirtilen varyasyonu siler.
        /// </summary>
        void DeleteVariation(ProductVariation productVariation);
    }
}
