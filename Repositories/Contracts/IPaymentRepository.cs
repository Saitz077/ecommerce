using Entities.Models;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public interface IPaymentRepository : IRepositoryBase<Payment>
    {
        /// <summary>
        /// Belirli bir siparişe ait tüm ödemeleri döndürür.
        /// </summary>
        /// <param name="orderId">Sipariş ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ödeme listesi.</returns>
        IEnumerable<Payment> GetPaymentsByOrderId(int orderId, bool trackChanges);

        /// <summary>
        /// Belirli bir ödeme işlemini ID ile getirir.
        /// </summary>
        /// <param name="paymentId">Ödeme ID'si.</param>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ödeme nesnesi.</returns>
        Payment? GetPaymentById(int paymentId, bool trackChanges);

        /// <summary>
        /// Tüm ödemeleri getirir (isteğe bağlı olarak takip etkinleştirilebilir).
        /// </summary>
        /// <param name="trackChanges">Değişiklik izleme etkinleştirilsin mi?</param>
        /// <returns>Ödemelerin listesi.</returns>
        IEnumerable<Payment> GetAllPayments(bool trackChanges);
    }
}
