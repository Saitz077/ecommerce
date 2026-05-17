using Entities.Models;

namespace Services.Contracts
{
    public interface IPaymentMethodService
    {
        /// <summary>
        /// Aktif ödeme yöntemlerini getirir.
        /// </summary>
        IEnumerable<PaymentMethod> GetActivePaymentMethods(bool trackChanges);

        /// <summary>
        /// Belirli bir ödeme yöntemini ID ile getirir.
        /// </summary>
        PaymentMethod? GetPaymentMethodById(int id, bool trackChanges);

        /// <summary>
        /// Tüm ödeme yöntemlerini getirir.
        /// </summary>
        IEnumerable<PaymentMethod> GetAllPaymentMethods(bool trackChanges);

        /// <summary>
        /// Yeni bir ödeme yöntemi oluşturur.
        /// </summary>
        void CreatePaymentMethod(PaymentMethod paymentMethod);

        /// <summary>
        /// Var olan bir ödeme yöntemini günceller.
        /// </summary>
        void UpdatePaymentMethod(PaymentMethod paymentMethod);

        /// <summary>
        /// Belirtilen bir ödeme yöntemini siler.
        /// </summary>
        void DeletePaymentMethod(PaymentMethod paymentMethod);
    }
}
