using Entities.Models;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public interface IProductImageRepository : IRepositoryBase<ProductImage>
    {
        /// <summary>
        /// Belirli bir ürüne ait tüm görselleri getirir.
        /// </summary>
        /// <param name="productId">Ürün ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ürün görselleri listesi.</returns>
        IEnumerable<ProductImage> GetImagesByProductId(int productId, bool trackChanges);

        /// <summary>
        /// Belirli bir görseli ID ile getirir.
        /// </summary>
        /// <param name="imageId">Görsel ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ürün görseli.</returns>
        ProductImage? GetImageById(int imageId, bool trackChanges);
    }
}
