using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class PaymentManager : IPaymentService
    {
        private readonly IRepositoryManager _repository;

        public PaymentManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public IEnumerable<Payment> GetPaymentsByOrderId(int orderId, bool trackChanges)
        {
            return _repository.PaymentRepository.GetPaymentsByOrderId(orderId, trackChanges);
        }

        public Payment? GetPaymentById(int paymentId, bool trackChanges)
        {
            if (paymentId <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(paymentId));

            return _repository.PaymentRepository.GetPaymentById(paymentId, trackChanges);
        }

        public void CreatePayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment), "Ödeme null olamaz.");

            _repository.PaymentRepository.Create(payment);
            _repository.Save();
        }

        public void UpdatePayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment), "Ödeme null olamaz.");

            _repository.PaymentRepository.Update(payment);
            _repository.Save();
        }

        public void DeletePayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment), "Ödeme null olamaz.");

            _repository.PaymentRepository.Delete(payment);
            _repository.Save();
        }
    }
}
