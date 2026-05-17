using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class PaymentMethodRepository : RepositoryBase<PaymentMethod>, IPaymentMethodRepository
    {
        public PaymentMethodRepository(RepositoryContext context) : base(context)
        {
        }

        /// <summary>
        /// Aktif ödeme yöntemlerini getirir.
        /// </summary>
        public IEnumerable<PaymentMethod> GetActivePaymentMethods(bool trackChanges)
        {
            return FindByCondition(pm => pm.IsActive, trackChanges)
                .OrderBy(pm => pm.Name)
                .ToList();
        }

        /// <summary>
        /// Belirli bir ödeme yöntemini ID (string) ile getirir.
        /// </summary>
        public PaymentMethod? GetPaymentMethodById(string paymentMethodId, bool trackChanges)
        {
            return FindByCondition(pm => pm.PaymentMethodId == paymentMethodId, trackChanges)
                .FirstOrDefault();
        }

        /// <summary>
        /// Belirli bir ödeme yöntemini ID (integer) ile getirir.
        /// </summary>
        public PaymentMethod? GetPaymentMethodById(int id, bool trackChanges)
        {
            return FindByCondition(pm => pm.PaymentMethodId == id.ToString(), trackChanges)
                .FirstOrDefault();
        }

        /// <summary>
        /// Tüm ödeme yöntemlerini getirir.
        /// </summary>
        public IEnumerable<PaymentMethod> GetAllPaymentMethods(bool trackChanges)
        {
            return FindAll(trackChanges)
                .OrderBy(pm => pm.Name)
                .ToList();
        }
    }
}
