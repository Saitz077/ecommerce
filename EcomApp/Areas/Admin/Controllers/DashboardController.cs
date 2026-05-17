using Entities.Enums;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace EcomApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
   public class DashboardController : Controller
    {
        private readonly IServiceManager _serviceManager;

        public DashboardController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public IActionResult Index()
        {
            var users = _serviceManager.UserService.GetAllUsers(false);
            var orders = _serviceManager.OrderService.GetAllOrders(false);
            var revenue = orders.Where(o => o.Status == OrderStatus.Delivered).Sum(o => o.TotalPrice);
            var expenses = orders.Sum(o => o.ShippingCost);

            // Sipariş değişim yüzdesi
            var now = DateTime.UtcNow;
            var lastMonthOrders = orders.Count(o => o.CreatedAt.Month == now.AddMonths(-1).Month);
            var currentMonthOrders = orders.Count(o => o.CreatedAt.Month == now.Month);
            var orderChangePercent = lastMonthOrders != 0 ? ((currentMonthOrders - lastMonthOrders) / (double)lastMonthOrders) * 100 : 0;

            var model = new DashboardViewModel
            {
                TotalUsers = users.Count(),
                TotalOrders = orders.Count(),
                Revenue = revenue,
                Expenses = expenses,
                OrderChangePercent = orderChangePercent
            };

            return View(model);
        }
    }

}
