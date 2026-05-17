using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class CartItemManager : ICartItemService
    {
        private readonly IRepositoryManager _repository;

        public CartItemManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public IEnumerable<CartItem> GetItemsByCartId(int cartId, bool trackChanges)
        {
            return _repository.CartItemRepository.GetItemsByCartId(cartId, trackChanges);
        }

        public IEnumerable<CartItem> GetItemsByUserId(int userId, bool trackChanges)
        {
            return _repository.CartItemRepository.GetItemsByUserId(userId, trackChanges);
        }

        public void CreateCartItem(CartItem cartItem)
        {
            if (cartItem == null)
                throw new ArgumentNullException(nameof(cartItem), "Sepet öğesi null olamaz.");

            _repository.CartItemRepository.Create(cartItem);
            _repository.Save();
        }

        public void UpdateCartItem(CartItem cartItem)
        {
            if (cartItem == null)
                throw new ArgumentNullException(nameof(cartItem), "Sepet öğesi null olamaz.");

            _repository.CartItemRepository.Update(cartItem);
            _repository.Save();
        }

        public void DeleteCartItem(CartItem cartItem)
        {
            if (cartItem == null)
                throw new ArgumentNullException(nameof(cartItem), "Sepet öğesi null olamaz.");

            _repository.CartItemRepository.Delete(cartItem);
            _repository.Save();
        }
    }
}
