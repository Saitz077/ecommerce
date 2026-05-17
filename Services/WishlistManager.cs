using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class WishlistManager : IWishlistService
    {
        private readonly IRepositoryManager _repository;

        public WishlistManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public IEnumerable<Wishlist> GetWishlistByUserId(int userId, bool trackChanges)
        {
            return _repository.WishlistRepository.GetWishlistByUserId(userId, trackChanges);
        }

        public void CreateWishlistItem(Wishlist wishlist)
        {
            if (wishlist == null)
                throw new ArgumentNullException(nameof(wishlist), "Favori öğesi null olamaz.");

            _repository.WishlistRepository.Create(wishlist);
            _repository.Save();
        }

        public void DeleteWishlistItem(Wishlist wishlist)
        {
            if (wishlist == null)
                throw new ArgumentNullException(nameof(wishlist), "Favori öğesi null olamaz.");

            _repository.WishlistRepository.Delete(wishlist);
            _repository.Save();
        }
    }
}
