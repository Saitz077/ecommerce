using Entities.Models;
using System.Collections.Generic;

namespace Services.Contracts
{
    public interface IReturnService
    {
        /// <summary>
        /// Belirli bir siparişe ait tüm iadeleri getirir.
        /// </summary>
        IEnumerable<Return> GetReturnsByOrderId(int orderId, bool trackChanges);

        /// <summary>
        /// Belirli bir iadeyi ID ile getirir.
        /// </summary>
        Return? GetReturnById(int returnId, bool trackChanges);

        /// <summary>
        /// Yeni bir iade oluşturur.
        /// </summary>
        void CreateReturn(Return returnObj);

        /// <summary>
        /// Var olan bir iadeyi günceller.
        /// </summary>
        void UpdateReturn(Return returnObj);

        /// <summary>
        /// Belirtilen iadeyi siler.
        /// </summary>
        void DeleteReturn(Return returnObj);
    }
}
