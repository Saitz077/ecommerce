using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class PaymentMethodManager : IPaymentMethodService
    {
        private readonly IRepositoryManager _repository;

        public PaymentMethodManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public IEnumerable<PaymentMethod> GetActivePaymentMethods(bool trackChanges)
        {
            return _repository.PaymentMethodRepository.GetActivePaymentMethods(trackChanges);
        }

        public PaymentMethod? GetPaymentMethodById(int id, bool trackChanges)
        {
            if (id <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(id));

            return _repository.PaymentMethodRepository.GetPaymentMethodById(id, trackChanges);
        }

        public IEnumerable<PaymentMethod> GetAllPaymentMethods(bool trackChanges)
        {
            return _repository.PaymentMethodRepository.GetAllPaymentMethods(trackChanges);
        }

        public void CreatePaymentMethod(PaymentMethod paymentMethod)
        {
            if (paymentMethod == null)
                throw new ArgumentNullException(nameof(paymentMethod), "Ödeme yöntemi null olamaz.");

            _repository.PaymentMethodRepository.Create(paymentMethod);
            _repository.Save();
        }

        public void UpdatePaymentMethod(PaymentMethod paymentMethod)
        {
            if (paymentMethod == null)
                throw new ArgumentNullException(nameof(paymentMethod), "Ödeme yöntemi null olamaz.");

            _repository.PaymentMethodRepository.Update(paymentMethod);
            _repository.Save();
        }

        public void DeletePaymentMethod(PaymentMethod paymentMethod)
        {
            if (paymentMethod == null)
                throw new ArgumentNullException(nameof(paymentMethod), "Ödeme yöntemi null olamaz.");

            _repository.PaymentMethodRepository.Delete(paymentMethod);
            _repository.Save();
        }
    }
}
