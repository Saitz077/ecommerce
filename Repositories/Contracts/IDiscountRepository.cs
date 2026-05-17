using Entities.Models;

namespace Repositories.Contracts
{
    public interface IDiscountRepository : IRepositoryBase<Discount>
    {
        Discount GetDiscountByCode(string code, bool trackChanges);
        Discount? GetDiscountById(int id, bool trackChanges);
        Discount GetActiveDiscountForProduct(int productId, bool trackChanges);
        IEnumerable<Discount> GetActiveDiscounts(bool trackChanges);
    }
}
