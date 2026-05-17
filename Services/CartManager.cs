using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;

namespace Services
{
    public class CartManager : ICartService
    {
        private readonly IRepositoryManager _repository;

        public CartManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public Cart? GetCartWithItems(int userId, bool trackChanges)
        {
            return _repository.CartRepository.GetCartWithItems(userId, trackChanges);
        }

        public Cart? GetCartByUserId(int userId, bool trackChanges)
        {
            return _repository.CartRepository.GetCartByUserId(userId, trackChanges);
        }

        public void CreateCart(Cart cart)
        {
            if (cart == null)
                throw new ArgumentNullException(nameof(cart), "Sepet null olamaz.");

            _repository.CartRepository.Create(cart);
            _repository.Save();
        }

        public void UpdateCart(Cart cart)
        {
            if (cart == null)
                throw new ArgumentNullException(nameof(cart), "Sepet null olamaz.");

            _repository.CartRepository.Update(cart);
            _repository.Save();
        }


        public void DeleteCart(Cart cart)
        {
            if (cart == null)
                throw new ArgumentNullException(nameof(cart), "Sepet null olamaz.");

            _repository.CartRepository.Delete(cart);
            _repository.Save();
        }
        public void UpdateCartTotalPrice(Cart cart)
        {
            if (cart == null)
                throw new ArgumentNullException(nameof(cart), "Sepet null olamaz.");

            var productPrices = _repository.ProductRepository.FindAll(trackChanges: false)
                                   .Where(p => cart.CartItems.Select(ci => ci.ProductId).Contains(p.ProductId))
                                   .ToDictionary(p => p.ProductId, p => p.Price);

            cart.TotalPrice = cart.CartItems.Sum(item => productPrices.ContainsKey(item.ProductId) ? productPrices[item.ProductId] * item.Quantity : 0);

            _repository.CartRepository.Update(cart);
            _repository.Save();
        }

    }
}
