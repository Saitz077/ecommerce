using Entities.Models;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class DiscountRepository : RepositoryBase<Discount>, IDiscountRepository
    {
        public DiscountRepository(RepositoryContext context) : base(context)
        {
        }

        public Discount GetActiveDiscountForProduct(int productId, bool trackChanges)
        {
            return FindByCondition(d => d.ProductId == productId && d.IsActive && d.StartDate <= DateTime.UtcNow && d.EndDate >= DateTime.UtcNow, trackChanges)
                .FirstOrDefault();
        }
        public Discount? GetDiscountById(int id, bool trackChanges)
        {
            return FindByCondition(d => d.DiscountId == id, trackChanges)
                .FirstOrDefault();
        }

        public Discount GetDiscountByCode(string code, bool trackChanges)
        {
            return FindByCondition(d => d.DiscountCode == code && d.IsActive && d.StartDate <= DateTime.UtcNow && d.EndDate >= DateTime.UtcNow, trackChanges)
                .FirstOrDefault();
        }

        public IEnumerable<Discount> GetActiveDiscounts(bool trackChanges)
        {
            return FindByCondition(d => d.IsActive && d.StartDate <= DateTime.UtcNow && d.EndDate >= DateTime.UtcNow, trackChanges)
                .ToList();
        }
    }
}
