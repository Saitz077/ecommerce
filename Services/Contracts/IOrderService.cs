using Entities.Models;

namespace Services.Contracts
{
    public interface IOrderService
    {
        IEnumerable<Order> GetOrdersByUserId(int userId, bool trackChanges); // Kullanıcıya ait siparişleri getir
        public IEnumerable<Order> GetAllOrders(bool trackChanges);
        public Order? GetOrderById(int id, bool trackChanges);
        Order GetOrderDetails(int id, bool trackChanges);
        void CreateOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(Order order);
    }
}
