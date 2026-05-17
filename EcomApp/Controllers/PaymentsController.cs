using Entities.Enums;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace EcomApp.Controllers
{
    [Route("[controller]/[action]")]
    public class PaymentController : Controller
    {
        private readonly IServiceManager _serviceManager;
        private readonly UserManager<User> _userManager;

        public PaymentController(IServiceManager serviceManager, UserManager<User> userManager)
        {
            _serviceManager = serviceManager;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcessPayment()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Kullanýcý bulunamadý. Lütfen giriþ yapýnýz.");
            }

            var cart = _serviceManager.CartService.GetCartWithItems(user.Id, false);
            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index", "Cart");
            }

            // Ödeme baþarýlý varsayýmý
            TempData["PaymentStatus"] = "Ödeme baþarýyla tamamlandý!";

            // Sipariþ oluþturma
            var order = new Order
            {
                UserId = user.Id,
                TotalPrice = cart.TotalPrice,
                ShippingAddress = "Müþterinin varsayýlan adresi",
                ShippingCost = 0,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                OrderItems = cart.CartItems.Select(cartItem => new OrderItem
                {
                    ProductId = cartItem.ProductId,
                    VariationId = cartItem.VariationId,
                    Quantity = cartItem.Quantity,
                    Price = cartItem.Product.Price
                }).ToList()
            };

            _serviceManager.OrderService.CreateOrder(order);

            // Sepeti temizle
            foreach (var cartItem in cart.CartItems.ToList())
            {
                _serviceManager.CartItemService.DeleteCartItem(cartItem);
            }

            // Sepet toplam fiyatýný sýfýrla
            cart.TotalPrice = 0;
            _serviceManager.CartService.UpdateCart(cart);

            return RedirectToAction("Index", "Order");
        }

    }
}
