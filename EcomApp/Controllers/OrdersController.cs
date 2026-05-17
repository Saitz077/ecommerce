using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Services.Contracts;
using Entities.Models;
using Entities.Enums;

namespace WebApp.Controllers
{
    [Route("[controller]/[action]")]
    public class OrderController : Controller
    {
        private readonly IServiceManager _serviceManager;
        private readonly UserManager<User> _userManager;

        public OrderController(IServiceManager serviceManager, UserManager<User> userManager)
        {
            _serviceManager = serviceManager;
            _userManager = userManager;
        }

        // Kullanýcýnýn kendi sipariþlerini listele
        public async Task<IActionResult> Index()
        {
            int userId = await GetCurrentUserIdAsync();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var orders = _serviceManager.OrderService.GetOrdersByUserId(userId, false);

            return View(orders);
        }

        // Sipariþ detaylarýný görüntüle
        public async Task<IActionResult> Details(int id)
        {
            int userId = await GetCurrentUserIdAsync();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var order = _serviceManager.OrderService.GetOrderDetails(id, false);
            if (order == null || order.UserId != userId)
            {
                return NotFound();
            }

            return View(order);
        }

        // Sipariþi iptal et (sadece kargo öncesi)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            int userId = await GetCurrentUserIdAsync();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var order = _serviceManager.OrderService.GetOrderDetails(id, false);
            if (order == null || order.UserId != userId || order.Status != OrderStatus.Pending)
            {
                return BadRequest("Sipariþ iptal edilemez.");
            }

            order.Status = OrderStatus.Cancelled;
            _serviceManager.OrderService.UpdateOrder(order);

            return RedirectToAction(nameof(Index));
        }

        // Ýade talebi baþlatma formunu göster
        public async Task<IActionResult> RequestReturn(int orderId, int productId)
        {
            int userId = await GetCurrentUserIdAsync();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var order = _serviceManager.OrderService.GetOrderDetails(orderId, false);
            if (order == null || order.UserId != userId || order.Status != OrderStatus.Delivered)
            {
                return BadRequest("Sadece teslim edilen sipariþler için iade talebi oluþturulabilir.");
            }

            var orderItem = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);
            if (orderItem == null)
            {
                return NotFound("Bu ürün sipariþte bulunmuyor.");
            }

            var returnRequest = new Return
            {
                OrderId = order.OrderId,
                UserId = userId,
                ProductId = productId,
                ReturnQuantity = orderItem.Quantity,
                ReturnCost = orderItem.Price * orderItem.Quantity,
                ReturnStatus = ReturnStatus.Requested
            };

            return View(returnRequest);
        }

        // Ýade talebi oluþtur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestReturn(Return returnRequest)
        {
            int userId = await GetCurrentUserIdAsync();
            if (userId == 0) return RedirectToAction("Login", "Account");

            var order = _serviceManager.OrderService.GetOrderDetails(returnRequest.OrderId, false);
            if (order == null || order.UserId != userId || order.Status != OrderStatus.Delivered)
            {
                return BadRequest("Sadece teslim edilen sipariþler için iade talebi oluþturulabilir.");
            }

            var existingReturn = _serviceManager.ReturnService.GetReturnsByOrderId(order.OrderId, false)
                .FirstOrDefault(r => r.ProductId == returnRequest.ProductId && (r.ReturnStatus == ReturnStatus.Requested || r.ReturnStatus == ReturnStatus.Approved));

            if (existingReturn != null)
            {
                return BadRequest("Bu ürün için zaten bir iade talebi bulunuyor.");
            }

            returnRequest.ReturnStatus = ReturnStatus.Requested;
            returnRequest.ReturnDate = DateTime.UtcNow;

            _serviceManager.ReturnService.CreateReturn(returnRequest);
            return RedirectToAction(nameof(Index));
        }

        // Kullanýcýnýn kimliðini al
        private async Task<int> GetCurrentUserIdAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            return user?.Id ?? 0;
        }
    }
}
