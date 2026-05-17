using Entities.Models;
using System.Collections.Generic;

namespace Services.Contracts
{
    public interface IReviewService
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
        /// Belirli bir kullanıcının yazdığı tüm yorumları getirir.
        /// </summary>
        IEnumerable<Review> GetReviewsByUserId(int userId, bool trackChanges);

        /// <summary>
        /// Onay durumuna göre yorumları getirir (ör. onaylı veya onaysız).
        /// </summary>
        IEnumerable<Review> GetReviewsByApprovalStatus(bool isApproved, bool trackChanges);

        /// <summary>
        /// Yeni bir yorum oluşturur.
        /// </summary>
        void CreateReview(Review review);

        /// <summary>
        /// Var olan bir yorumu günceller.
        /// </summary>
        void UpdateReview(Review review);

        /// <summary>
        /// Belirtilen bir yorumu siler.
        /// </summary>
        void DeleteReview(Review review);
    }
}
