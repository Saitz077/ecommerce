using System.Collections.Generic;
using System.Linq;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories
{
    public class ProductRepository : RepositoryBase<Product>, IProductRepository
    {
        public ProductRepository(RepositoryContext repositoryContext) : base(repositoryContext) { }

        public IEnumerable<Product> GetAllProducts(bool trackChanges) =>
            FindAll(trackChanges)
           .Include(p => p.ProductImages) // Resimleri de getir
            .OrderBy(p => p.Name)
            .ToList();

        public Product GetProductById(int id, bool trackChanges) =>
            FindByCondition(p => p.ProductId == id, trackChanges)
            .Include(p => p.ProductImages) // Resimleri de getir
            .FirstOrDefault();

        public IEnumerable<Product> GetProductsByCategory(int categoryId, bool trackChanges) =>
            FindByCondition(p => p.CategoryId == categoryId, trackChanges)
            .ToList();

        public IEnumerable<Product> SearchProducts(string searchTerm, bool trackChanges)
        {
            return FindByCondition(p =>
                    EF.Functions.Like(p.Name, $"%{searchTerm}%") ||
                    EF.Functions.Like(p.Description, $"%{searchTerm}%"), trackChanges)
                .Include(p => p.ProductImages) // Resim ilişkisini dahil et
                .ToList();
        }


        public IEnumerable<Product> GetFeaturedProducts(bool trackChanges) =>
            FindByCondition(p => p.IsFeatured, trackChanges) // `IsFeatured` özelliği eklendi
            .ToList();

        public IEnumerable<Product> GetProductsInPriceRange(decimal minPrice, decimal maxPrice, bool trackChanges) =>
            FindByCondition(p => p.Price >= minPrice && p.Price <= maxPrice, trackChanges)
            .ToList();

        public IEnumerable<Product> GetDiscountedProducts(bool trackChanges) =>
            FindByCondition(p => p.Discounts.Any(), trackChanges) // `Discounts > 0` yerine `Any()` kullanıldı
            .Include(p => p.Discounts) // İndirimleri dahil etmek için Include
            .ToList();

        public IEnumerable<Product> GetAvailableStockProducts(bool trackChanges) =>
            FindByCondition(p => p.StockQuantity > 0, trackChanges)
            .ToList();
    }
}
