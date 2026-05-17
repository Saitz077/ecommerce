using Entities.Models;

namespace Repositories.Contracts
{
    public interface IOrderItemRepository : IRepositoryBase<OrderItem>
    {
        IEnumerable<OrderItem> GetOrderItemsByOrderId(int orderId, bool trackChanges);
        OrderItem GetOrderItemById(int orderItemId, bool trackChanges);
    }
}
