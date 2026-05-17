using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class OrderManager : IOrderService
    {
        private readonly IRepositoryManager _repository;

        public OrderManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }
        public IEnumerable<Order> GetAllOrders(bool trackChanges)
        {
            return _repository.OrderRepository.GetAllOrders(trackChanges);
        }
        public Order? GetOrderById(int id, bool trackChanges)
        {
            if (id <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(id));

            return _repository.OrderRepository.GetOrderDetails(id, trackChanges);
        }
        public IEnumerable<Order> GetOrdersByUserId(int userId, bool trackChanges)
        {
            return _repository.OrderRepository.GetOrdersByUserId(userId, trackChanges);
        }

        public Order? GetOrderDetails(int id, bool trackChanges)
        {
            if (id <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(id));

            return _repository.OrderRepository.GetOrderDetails(id, trackChanges);
        }

        /// <summary>
        /// Yeni bir sipariş oluşturur.
        /// </summary>
        public void CreateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order), "Sipariş null olamaz.");

            _repository.OrderRepository.Create(order);
            _repository.Save();
        }

        /// <summary>
        /// Var olan bir siparişi günceller.
        /// </summary>
        public void UpdateOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order), "Sipariş null olamaz.");

            _repository.OrderRepository.Update(order);
            _repository.Save();
        }

        /// <summary>
        /// Belirtilen siparişi siler.
        /// </summary>
        public void DeleteOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order), "Sipariş null olamaz.");

            _repository.OrderRepository.Delete(order);
            _repository.Save();
        }
    }
}
