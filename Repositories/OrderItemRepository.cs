using Entities.Models;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrderItemRepository : RepositoryBase<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(RepositoryContext context) : base(context)
        {
        }

        public IEnumerable<OrderItem> GetOrderItemsByOrderId(int orderId, bool trackChanges)
        {
            return FindByCondition(oi => oi.OrderId == orderId, trackChanges)
                .Include(oi => oi.Product) // Ürün bilgilerini dahil et
                .Include(oi => oi.ProductVariation) // Ürün varyasyonlarını dahil et
                .ToList();
        }

        public OrderItem GetOrderItemById(int orderItemId, bool trackChanges)
        {
            return FindByCondition(oi => oi.OrderItemId == orderItemId, trackChanges)
                .Include(oi => oi.Product) // Ürün bilgilerini dahil et
                .Include(oi => oi.ProductVariation) // Ürün varyasyonlarını dahil et
                .FirstOrDefault();
        }
    }
}
