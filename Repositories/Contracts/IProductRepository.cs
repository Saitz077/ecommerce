using Entities.Models;

namespace Repositories.Contracts
{
    public interface IProductRepository : IRepositoryBase<Product>
    {
        IEnumerable<Product> GetAllProducts(bool trackChanges);
        Product GetProductById(int id, bool trackChanges);
        IEnumerable<Product> GetProductsByCategory(int categoryId, bool trackChanges);
        IEnumerable<Product> SearchProducts(string searchTerm, bool trackChanges);
        IEnumerable<Product> GetFeaturedProducts(bool trackChanges);
        IEnumerable<Product> GetProductsInPriceRange(decimal minPrice, decimal maxPrice, bool trackChanges);
        IEnumerable<Product> GetDiscountedProducts(bool trackChanges);
        IEnumerable<Product> GetAvailableStockProducts(bool trackChanges);
    }
}
