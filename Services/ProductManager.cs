using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;

namespace Services
{
    public class ProductManager : IProductService
    {
        private readonly IRepositoryManager _repository;

        public ProductManager(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public IEnumerable<Product> GetAllProducts(bool trackChanges)
        {
            return _repository.ProductRepository.GetAllProducts(trackChanges);
        }

        public Product? GetOneProduct(int id, bool trackChanges)
        {
            var product = _repository.ProductRepository.GetProductById(id, trackChanges);
            if (product != null)
            {
                product.Reviews = _repository.ReviewRepository.GetReviewsByProductId(id, trackChanges).ToList();
            }
            return product;
        }

        public void CreateProduct(Product product)
        {
            _repository.ProductRepository.Create(product);
            _repository.Save();
        }

        public void UpdateProduct(Product product)
        {
            _repository.ProductRepository.Update(product);
            _repository.Save();
        }

        public void DeleteProduct(Product product)
        {
            _repository.ProductRepository.Delete(product);
            _repository.Save();
        }
        public IEnumerable<Product> SearchProducts(string searchTerm, bool trackChanges)
        {
            return _repository.ProductRepository.SearchProducts(searchTerm, trackChanges);
        }
    }
}
