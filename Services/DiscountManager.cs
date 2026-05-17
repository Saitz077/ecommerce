using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class DiscountManager : IDiscountService
    {
        private readonly IRepositoryManager _repository;

        public DiscountManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        /// <summary>
        /// Tüm indirimleri getirir.
        /// </summary>
        public IEnumerable<Discount> GetAllDiscounts(bool trackChanges)
        {
            return _repository.DiscountRepository.GetActiveDiscounts(trackChanges); // Repository'deki metodu çağır
        }

        /// <summary>
        /// Belirli bir ID'ye sahip indirimi getirir.
        /// </summary>
        public Discount? GetDiscountById(int id, bool trackChanges)
        {
            if (id <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(id));

            return _repository.DiscountRepository.GetDiscountById(id, trackChanges); // Repository metodu
        }

        /// <summary>
        /// Yeni bir indirim oluşturur.
        /// </summary>
        public void CreateDiscount(Discount discount)
        {
            if (discount == null)
                throw new ArgumentNullException(nameof(discount), "İndirim null olamaz.");

            _repository.DiscountRepository.Create(discount); // Repository metodu
            _repository.Save();
        }

        /// <summary>
        /// Var olan bir indirimi günceller.
        /// </summary>
        public void UpdateDiscount(Discount discount)
        {
            if (discount == null)
                throw new ArgumentNullException(nameof(discount), "İndirim null olamaz.");

            _repository.DiscountRepository.Update(discount); // Repository metodu
            _repository.Save();
        }

        /// <summary>
        /// Belirtilen indirimi siler.
        /// </summary>
        public void DeleteDiscount(Discount discount)
        {
            if (discount == null)
                throw new ArgumentNullException(nameof(discount), "İndirim null olamaz.");

            _repository.DiscountRepository.Delete(discount); // Repository metodu
            _repository.Save();
        }
    }
}
