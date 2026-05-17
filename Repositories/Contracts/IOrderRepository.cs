using Entities.Models;

namespace Repositories.Contracts
{
    public interface IOrderRepository : IRepositoryBase<Order>
    {
        IEnumerable<Order> GetOrdersByUserId(int userId, bool trackChanges);
        Order GetOrderDetails(int orderId, bool trackChanges);
        IEnumerable<Order> GetAllOrders(bool trackChanges);
    }
}
