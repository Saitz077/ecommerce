using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class ProductImageRepository : RepositoryBase<ProductImage>, IProductImageRepository
    {
        public ProductImageRepository(RepositoryContext context) : base(context)
        {
        }

        /// <summary>
        /// Belirli bir ürüne ait tüm görselleri getirir.
        /// </summary>
        public IEnumerable<ProductImage> GetImagesByProductId(int productId, bool trackChanges)
        {
            return FindByCondition(pi => pi.ProductId == productId, trackChanges)
                .ToList();
        }

        /// <summary>
        /// Belirli bir görseli ID ile getirir.
        /// </summary>
        public ProductImage? GetImageById(int imageId, bool trackChanges)
        {
            return FindByCondition(pi => pi.ImageId == imageId, trackChanges)
                .FirstOrDefault();
        }
    }
}
