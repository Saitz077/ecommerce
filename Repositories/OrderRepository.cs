using Entities.Models;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrderRepository : RepositoryBase<Order>, IOrderRepository
    {
        public OrderRepository(RepositoryContext context) : base(context)
        {
        }

        public IEnumerable<Order> GetOrdersByUserId(int userId, bool trackChanges)
        {
            return FindByCondition(o => o.UserId == userId, trackChanges)
                .Include(o => o.OrderItems) // Sipariş Kalemlerini dahil et
                .ThenInclude(oi => oi.Product) // Ürün bilgilerini dahil et
                .Include(o => o.Payments) // Ödemeleri dahil et
                .OrderByDescending(o => o.CreatedAt) // Tarihe göre sıralama
                .ToList();
        }

        public Order GetOrderDetails(int orderId, bool trackChanges)
        {
            return FindByCondition(o => o.OrderId == orderId, trackChanges)
                .Include(o => o.OrderItems) // Sipariş Kalemlerini dahil et
                .ThenInclude(oi => oi.Product) // Ürün bilgilerini dahil et
                .Include(o => o.Payments) // Ödemeleri dahil et
                .FirstOrDefault();
        }
        // Tüm siparişleri getiren metod
        public IEnumerable<Order> GetAllOrders(bool trackChanges)
        {
            return FindAll(trackChanges)
                .Include(o => o.User) // Kullanıcı bilgilerini dahil et
                .Include(o => o.OrderItems) // Sipariş kalemlerini dahil et
                .ThenInclude(oi => oi.Product) // Ürün bilgilerini dahil et
                .Include(o => o.Payments) // Ödeme bilgilerini dahil et
                .OrderByDescending(o => o.CreatedAt) // En yeni siparişleri önce getir
                .ToList();
        }

    }
}
