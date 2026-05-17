using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace EcomApp.Controllers
{
        [Route("[controller]/[action]")]
        public class WishlistController : Controller
        {
            private readonly IServiceManager _serviceManager;
            private readonly UserManager<User> _userManager;

            public WishlistController(IServiceManager serviceManager, UserManager<User> userManager)
            {
                _serviceManager = serviceManager;
                _userManager = userManager;
            }

            public async Task<IActionResult> Index()
            {
                // Kullanıcıyı al
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                return RedirectToAction("Login", "Account");

            }

            var wishlist = _serviceManager.WishlistService.GetWishlistByUserId(user.Id, false);
                return View(wishlist);
            }

            [HttpPost]
            public async Task<IActionResult> Add(int productId)
            {
                // Kullanıcıyı al
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                return RedirectToAction("Login", "Account");

            }

            // Favorilere ekle
            var wishlistItem = new Wishlist { UserId = user.Id, ProductId = productId };
                _serviceManager.WishlistService.CreateWishlistItem(wishlistItem);

                return RedirectToAction("Index");
            }

            [HttpPost]
            public async Task<IActionResult> Remove(int wishlistId)
            {
                // Kullanıcıyı al
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                return RedirectToAction("Login", "Account");

            }

            var wishlistItem = _serviceManager.WishlistService
                    .GetWishlistByUserId(user.Id, true)
                    .FirstOrDefault(w => w.WishlistId == wishlistId);

                if (wishlistItem != null)
                {
                    _serviceManager.WishlistService.DeleteWishlistItem(wishlistItem);
                }

                return RedirectToAction("Index");
            }
        }


}
