using Entities.Models;
using System.Collections.Generic;

namespace Repositories.Contracts
{
    public interface IReviewRepository : IRepositoryBase<Review>
    {
        /// <summary>
        /// Tüm yorumları getirir.
        /// </summary>
        IEnumerable<Review> GetAllReviews(bool trackChanges);

        /// <summary>
        /// Belirli bir yorumu ID ile getirir.
        /// </summary>
        Review? GetReviewById(int reviewId, bool trackChanges);

        /// <summary>
        /// Belirli bir ürüne ait tüm yorumları getirir.
        /// </summary>
        IEnumerable<Review> GetReviewsByProductId(int productId, bool trackChanges);

        /// <summary>
        /// Belirli bir kullanıcının yazdığı yorumları getirir.
        /// </summary>
        IEnumerable<Review> GetReviewsByUserId(int userId, bool trackChanges);

        /// <summary>
        /// Onay durumuna göre yorumları getirir (ör. onaylı veya onaysız).
        /// </summary>
        IEnumerable<Review> GetReviewsByApprovalStatus(bool isApproved, bool trackChanges);
    }
}
