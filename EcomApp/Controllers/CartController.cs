using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace EcomApp.Controllers
{
    [Route("[controller]/[action]")]
    public class CartController : Controller
    {
        private readonly IServiceManager _serviceManager;
        private readonly UserManager<User> _userManager;

        public CartController(IServiceManager serviceManager, UserManager<User> userManager)
        {
            _serviceManager = serviceManager;
            _userManager = userManager;
        }

        // Kullan�c�n�n sepetini g�r�nt�leme
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");

            }

            var cart = _serviceManager.CartService.GetCartWithItems(user.Id, false);
            return View(cart);
        }

        // �r�n� sepete ekleme
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");

            }

            var cart = _serviceManager.CartService.GetCartByUserId(user.Id, true);
            if (cart == null)
            {
                cart = new Cart { UserId = user.Id, TotalPrice = 0 };
                _serviceManager.CartService.CreateCart(cart);
            }

            var existingCartItem = cart.CartItems.FirstOrDefault(c => c.ProductId == productId);
            if (existingCartItem != null)
            {
                existingCartItem.Quantity += quantity;
                _serviceManager.CartItemService.UpdateCartItem(existingCartItem);
            }
            else
            {
                var cartItem = new CartItem { CartId = cart.CartId, ProductId = productId, Quantity = quantity };
                _serviceManager.CartItemService.CreateCartItem(cartItem);
            }

            // Sepetin toplam fiyat�n� g�ncelle
            _serviceManager.CartService.UpdateCartTotalPrice(cart);

            return RedirectToAction("Index");
        }

        // Sepetten �r�n� kald�rma
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");

            }

            var cartItem = _serviceManager.CartItemService.GetItemsByUserId(user.Id, true)
                .FirstOrDefault(c => c.CartItemId == cartItemId);

            if (cartItem != null)
            {
                _serviceManager.CartItemService.DeleteCartItem(cartItem);

                // Sepetin toplam fiyat�n� g�ncelle
                var cart = _serviceManager.CartService.GetCartByUserId(user.Id, true);
                _serviceManager.CartService.UpdateCartTotalPrice(cart);
            }

            return RedirectToAction("Index");
        }

        // Sepette �r�n miktar�n� art�rma
        [HttpPost]
        public async Task<IActionResult> IncreaseQuantity(int cartItemId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");

            }

            var cartItem = _serviceManager.CartItemService.GetItemsByUserId(user.Id, true)
                .FirstOrDefault(c => c.CartItemId == cartItemId);

            if (cartItem != null)
            {
                cartItem.Quantity++;
                _serviceManager.CartItemService.UpdateCartItem(cartItem);

                // Sepetin toplam fiyat�n� g�ncelle
                var cart = _serviceManager.CartService.GetCartByUserId(user.Id, true);
                _serviceManager.CartService.UpdateCartTotalPrice(cart);
            }

            return RedirectToAction("Index");
        }

        // Sepette �r�n miktar�n� azaltma
        [HttpPost]
        public async Task<IActionResult> DecreaseQuantity(int cartItemId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");

            }

            var cartItem = _serviceManager.CartItemService.GetItemsByUserId(user.Id, true)
                .FirstOrDefault(c => c.CartItemId == cartItemId);

            if (cartItem != null && cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
                _serviceManager.CartItemService.UpdateCartItem(cartItem);

                // Sepetin toplam fiyat�n� g�ncelle
                var cart = _serviceManager.CartService.GetCartByUserId(user.Id, true);
                _serviceManager.CartService.UpdateCartTotalPrice(cart);
            }

            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> ProceedToPayment()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");

            }

            var cart = _serviceManager.CartService.GetCartWithItems(user.Id, false);
            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index", "Payment");
        }


    }
}
