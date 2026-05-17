using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class OrderItemManager : IOrderItemService
    {
        private readonly IRepositoryManager _repository;

        public OrderItemManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        /// <summary>
        /// Tüm sipariş kalemlerini getirir.
        /// </summary>
       /* public IEnumerable<OrderItem> GetAllOrderItems(bool trackChanges)
        {
            return _repository.OrderItemRepository.GetAll(trackChanges);
        }*/

        /// <summary>
        /// Belirli bir sipariş kalemini ID ile getirir.
        /// </summary>
        public OrderItem? GetOrderItemById(int id, bool trackChanges)
        {
            if (id <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(id));

            return _repository.OrderItemRepository.GetOrderItemById(id, trackChanges);
        }

        /// <summary>
        /// Yeni bir sipariş kalemi oluşturur.
        /// </summary>
        public void CreateOrderItem(OrderItem orderItem)
        {
            if (orderItem == null)
                throw new ArgumentNullException(nameof(orderItem), "Sipariş kalemi null olamaz.");

            _repository.OrderItemRepository.Create(orderItem);
            _repository.Save();
        }

        /// <summary>
        /// Var olan bir sipariş kalemini günceller.
        /// </summary>
        public void UpdateOrderItem(OrderItem orderItem)
        {
            if (orderItem == null)
                throw new ArgumentNullException(nameof(orderItem), "Sipariş kalemi null olamaz.");

            _repository.OrderItemRepository.Update(orderItem);
            _repository.Save();
        }

        /// <summary>
        /// Belirtilen sipariş kalemini siler.
        /// </summary>
        public void DeleteOrderItem(OrderItem orderItem)
        {
            if (orderItem == null)
                throw new ArgumentNullException(nameof(orderItem), "Sipariş kalemi null olamaz.");

            _repository.OrderItemRepository.Delete(orderItem);
            _repository.Save();
        }
    }
}
