using Entities.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;

namespace Services
{
    public class ReviewManager : IReviewService
    {
        private readonly IRepositoryManager _repository;

        public ReviewManager(IRepositoryManager repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository null olamaz.");
        }

        public IEnumerable<Review> GetAllReviews(bool trackChanges)
        {
            return _repository.ReviewRepository.GetAllReviews(trackChanges);
        }

        public Review? GetReviewById(int reviewId, bool trackChanges)
        {
            if (reviewId <= 0)
                throw new ArgumentException("ID sıfırdan büyük olmalıdır.", nameof(reviewId));

            return _repository.ReviewRepository.GetReviewById(reviewId, trackChanges);
        }

        public IEnumerable<Review> GetReviewsByProductId(int productId, bool trackChanges)
        {
            if (productId <= 0)
                throw new ArgumentException("Ürün ID'si sıfırdan büyük olmalıdır.", nameof(productId));

            return _repository.ReviewRepository.GetReviewsByProductId(productId, trackChanges);
        }

        public IEnumerable<Review> GetReviewsByUserId(int userId, bool trackChanges)
        {
            if (userId <= 0)
                throw new ArgumentException("Kullanıcı ID'si sıfırdan büyük olmalıdır.", nameof(userId));

            return _repository.ReviewRepository.GetReviewsByUserId(userId, trackChanges);
        }

        public IEnumerable<Review> GetReviewsByApprovalStatus(bool isApproved, bool trackChanges)
        {
            return _repository.ReviewRepository.GetReviewsByApprovalStatus(isApproved, trackChanges);
        }

        public void CreateReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review), "Yorum null olamaz.");

            _repository.ReviewRepository.Create(review);
            _repository.Save();
        }

        public void UpdateReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review), "Yorum null olamaz.");

            _repository.ReviewRepository.Update(review);
            _repository.Save();
        }

        public void DeleteReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review), "Yorum null olamaz.");

            _repository.ReviewRepository.Delete(review);
            _repository.Save();
        }
    }
}
