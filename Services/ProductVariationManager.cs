using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class ProductVariationManager : IProductVariationService
    {
        private readonly IRepositoryManager _repository;

        public ProductVariationManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public IEnumerable<ProductVariation> GetVariationsByProductId(int productId, bool trackChanges)
        {
            return _repository.ProductVariationRepository.GetVariationsByProductId(productId, trackChanges);
        }

        public ProductVariation? GetVariationById(int variationId, bool trackChanges)
        {
            if (variationId <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(variationId));

            return _repository.ProductVariationRepository.GetVariationById(variationId, trackChanges);
        }

        public void CreateVariation(ProductVariation productVariation)
        {
            if (productVariation == null)
                throw new ArgumentNullException(nameof(productVariation), "Varyasyon null olamaz.");

            _repository.ProductVariationRepository.Create(productVariation);
            _repository.Save();
        }

        public void UpdateVariation(ProductVariation productVariation)
        {
            if (productVariation == null)
                throw new ArgumentNullException(nameof(productVariation), "Varyasyon null olamaz.");

            _repository.ProductVariationRepository.Update(productVariation);
            _repository.Save();
        }

        public void DeleteVariation(ProductVariation productVariation)
        {
            if (productVariation == null)
                throw new ArgumentNullException(nameof(productVariation), "Varyasyon null olamaz.");

            _repository.ProductVariationRepository.Delete(productVariation);
            _repository.Save();
        }
    }
}
