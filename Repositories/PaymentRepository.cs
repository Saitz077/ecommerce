using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class PaymentRepository : RepositoryBase<Payment>, IPaymentRepository
    {
        public PaymentRepository(RepositoryContext context) : base(context)
        {
        }

        /// <summary>
        /// Belirli bir siparişe ait tüm ödemeleri getirir.
        /// </summary>
        public IEnumerable<Payment> GetPaymentsByOrderId(int orderId, bool trackChanges)
        {
            return FindByCondition(p => p.OrderId == orderId, trackChanges)
                .ToList();
        }

        /// <summary>
        /// Belirli bir ödeme işlemini ID ile getirir.
        /// </summary>
        public Payment? GetPaymentById(int paymentId, bool trackChanges)
        {
            return FindByCondition(p => p.PaymentId == paymentId, trackChanges)
                .FirstOrDefault();
        }

        /// <summary>
        /// Tüm ödemeleri getirir.
        /// </summary>
        public IEnumerable<Payment> GetAllPayments(bool trackChanges)
        {
            return FindAll(trackChanges)
                .OrderBy(p => p.PaymentDate)
                .ToList();
        }
    }
}
