using Entities.Models;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public interface IPaymentMethodRepository : IRepositoryBase<PaymentMethod>
    {
        /// <summary>
        /// Aktif ödeme yöntemlerini döndürür.
        /// </summary>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Aktif ödeme yöntemleri listesi.</returns>
        IEnumerable<PaymentMethod> GetActivePaymentMethods(bool trackChanges);

        /// <summary>
        /// Belirli bir ödeme yöntemini ID ile getirir (string ID kullanılarak).
        /// </summary>
        /// <param name="paymentMethodId">Ödeme yöntemi ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ödeme yöntemi nesnesi.</returns>
        PaymentMethod? GetPaymentMethodById(string paymentMethodId, bool trackChanges);

        /// <summary>
        /// Belirli bir ödeme yöntemini ID ile getirir (integer ID kullanılarak).
        /// </summary>
        /// <param name="id">Ödeme yöntemi ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ödeme yöntemi nesnesi.</returns>
        PaymentMethod? GetPaymentMethodById(int id, bool trackChanges);

        /// <summary>
        /// Tüm ödeme yöntemlerini getirir.
        /// </summary>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ödeme yöntemleri listesi.</returns>
        IEnumerable<PaymentMethod> GetAllPaymentMethods(bool trackChanges);
    }
}
