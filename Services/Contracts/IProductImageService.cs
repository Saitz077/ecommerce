using Entities.Models;
using System.Collections.Generic;

namespace Services.Contracts
{
    public interface IProductImageService
    {
        /// <summary>
        /// Belirli bir ürüne ait tüm görselleri getirir.
        /// </summary>
        IEnumerable<ProductImage> GetImagesByProductId(int productId, bool trackChanges);

        /// <summary>
        /// Belirli bir görseli ID ile getirir.
        /// </summary>
        ProductImage? GetImageById(int imageId, bool trackChanges);

        /// <summary>
        /// Yeni bir görsel ekler.
        /// </summary>
        void CreateImage(ProductImage productImage);

        /// <summary>
        /// Var olan bir görseli günceller.
        /// </summary>
        void UpdateImage(ProductImage productImage);

        /// <summary>
        /// Belirtilen görseli siler.
        /// </summary>
        void DeleteImage(ProductImage productImage);
    }
}
