using Entities.Models;

namespace Services.Contracts
{
    public interface IDiscountService
    {
        IEnumerable<Discount> GetAllDiscounts(bool trackChanges);
        Discount? GetDiscountById(int id, bool trackChanges);
        void CreateDiscount(Discount discount);
        void UpdateDiscount(Discount discount);
        void DeleteDiscount(Discount discount);
    }
}
