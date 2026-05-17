using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class ProductImageManager : IProductImageService
    {
        private readonly IRepositoryManager _repository;

        public ProductImageManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public IEnumerable<ProductImage> GetImagesByProductId(int productId, bool trackChanges)
        {
            return _repository.ProductImageRepository.GetImagesByProductId(productId, trackChanges);
        }

        public ProductImage? GetImageById(int imageId, bool trackChanges)
        {
            if (imageId <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(imageId));

            return _repository.ProductImageRepository.GetImageById(imageId, trackChanges);
        }

        public void CreateImage(ProductImage productImage)
        {
            if (productImage == null)
                throw new ArgumentNullException(nameof(productImage), "Görsel null olamaz.");

            _repository.ProductImageRepository.Create(productImage);
            _repository.Save();
        }

        public void UpdateImage(ProductImage productImage)
        {
            if (productImage == null)
                throw new ArgumentNullException(nameof(productImage), "Görsel null olamaz.");

            _repository.ProductImageRepository.Update(productImage);
            _repository.Save();
        }

        public void DeleteImage(ProductImage productImage)
        {
            if (productImage == null)
                throw new ArgumentNullException(nameof(productImage), "Görsel null olamaz.");

            _repository.ProductImageRepository.Delete(productImage);
            _repository.Save();
        }
    }
}
