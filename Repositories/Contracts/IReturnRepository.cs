using Entities.Models;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public interface IReturnRepository : IRepositoryBase<Return>
    {
        /// <summary>
        /// Belirli bir siparişe ait tüm iadeleri getirir.
        /// </summary>
        IEnumerable<Return> GetReturnsByOrderId(int orderId, bool trackChanges);

        /// <summary>
        /// Belirli bir iadeyi ID ile getirir.
        /// </summary>
        Return? GetById(int returnId, bool trackChanges);
    }
}
