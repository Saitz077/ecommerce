using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace EcomApp.Controllers
{
    [Route("[controller]/[action]")]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IActionResult GetReviews(int productId)
        {
            var reviews = _reviewService.GetReviewsByProductId(productId, false);
            ViewBag.ProductId = productId; // Form için gerekli
            return View(reviews);
        }


        [HttpPost]
        public IActionResult CreateReview(int productId, int userId, int rating, string comment)
        {
            var review = new Review
            {
                ProductId = productId,
                UserId = userId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow,
                IsApproved = false
            };

            _reviewService.CreateReview(review);
            return RedirectToAction("GetReviews", new { productId });
        }
    }
}
