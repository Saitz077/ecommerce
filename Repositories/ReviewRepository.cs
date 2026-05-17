using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Repositories
{
    public class ReviewRepository : RepositoryBase<Review>, IReviewRepository
    {
        public ReviewRepository(RepositoryContext context) : base(context)
        {
        }

        public IEnumerable<Review> GetAllReviews(bool trackChanges)
        {
            return FindAll(trackChanges)
                .OrderBy(r => r.CreatedAt) // Yorumların tarihe göre sıralanması
                .ToList();
        }

        public Review? GetReviewById(int reviewId, bool trackChanges)
        {
            return FindByCondition(r => r.ReviewId == reviewId, trackChanges)
                .FirstOrDefault();
        }

        public IEnumerable<Review> GetReviewsByProductId(int productId, bool trackChanges)
        {
            return FindByCondition(r => r.ProductId == productId, trackChanges)
                .OrderBy(r => r.CreatedAt)
                .ToList();
        }

        public IEnumerable<Review> GetReviewsByUserId(int userId, bool trackChanges)
        {
            return FindByCondition(r => r.UserId == userId, trackChanges)
                .OrderBy(r => r.CreatedAt)
                .ToList();
        }

        public IEnumerable<Review> GetReviewsByApprovalStatus(bool isApproved, bool trackChanges)
        {
            return FindByCondition(r => r.IsApproved == isApproved, trackChanges)
                .OrderBy(r => r.CreatedAt)
                .ToList();
        }
    }
}
