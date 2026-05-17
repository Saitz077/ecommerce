using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class ProductVariationRepository : RepositoryBase<ProductVariation>, IProductVariationRepository
    {
        public ProductVariationRepository(RepositoryContext context) : base(context)
        {
        }

        /// <summary>
        /// Belirli bir ürüne ait tüm varyasyonları getirir.
        /// </summary>
        public IEnumerable<ProductVariation> GetVariationsByProductId(int productId, bool trackChanges)
        {
            return FindByCondition(pv => pv.ProductId == productId, trackChanges)
                .Include(pv => pv.Product) // Ürün bilgilerini dahil et
                .ToList();
        }

        /// <summary>
        /// Belirli bir varyasyonu ID ile getirir.
        /// </summary>
        public ProductVariation? GetVariationById(int variationId, bool trackChanges)
        {
            return FindByCondition(pv => pv.VariationId == variationId, trackChanges)
                .Include(pv => pv.Product) // Ürün bilgilerini dahil et
                .FirstOrDefault();
        }
    }
}
