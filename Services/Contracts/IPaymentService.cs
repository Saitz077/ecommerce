using Entities.Models;

namespace Services.Contracts
{
    public interface IPaymentService
    {
        /// <summary>
        /// Belirli bir siparişe ait tüm ödemeleri getirir.
        /// </summary>
        IEnumerable<Payment> GetPaymentsByOrderId(int orderId, bool trackChanges);

        /// <summary>
        /// Belirli bir ödeme işlemini ID ile getirir.
        /// </summary>
        Payment? GetPaymentById(int paymentId, bool trackChanges);

        /// <summary>
        /// Yeni bir ödeme oluşturur.
        /// </summary>
        void CreatePayment(Payment payment);

        /// <summary>
        /// Var olan bir ödemeyi günceller.
        /// </summary>
        void UpdatePayment(Payment payment);

        /// <summary>
        /// Belirtilen bir ödemeyi siler.
        /// </summary>
        void DeletePayment(Payment payment);
    }
}
