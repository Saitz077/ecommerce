using Entities.Models;

namespace Services.Contracts
{
    public interface IOrderItemService
    {
       // IEnumerable<OrderItem> GetAllOrderItems(bool trackChanges);
        OrderItem? GetOrderItemById(int id, bool trackChanges);
        void CreateOrderItem(OrderItem orderItem);
        void UpdateOrderItem(OrderItem orderItem);
        void DeleteOrderItem(OrderItem orderItem);
    }
}
