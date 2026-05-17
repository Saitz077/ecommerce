using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using Entities.Models;
using System.Linq;
using Entities.Enums;

namespace WebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminOrderController : Controller
    {
        private readonly IServiceManager _serviceManager;

        public AdminOrderController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // T�m sipari�leri listeleme
        public IActionResult Index()
        {
            var orders = _serviceManager.OrderService.GetAllOrders(false);
            return View(orders);
        }

        // Sipari� detaylar�n� getirme
        public IActionResult Details(int id)
        {
            var order = _serviceManager.OrderService.GetOrderById(id, false);
            if (order == null)
                return NotFound("Sipari� bulunamad�.");
            return View(order);
        }

        // Sipari� durumunu g�ncelleme (Form ile)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, OrderStatus status)
        {
            var order = _serviceManager.OrderService.GetOrderById(id, true);
            if (order == null)
                return NotFound("Sipari� bulunamad�.");

            order.Status = status;
            _serviceManager.OrderService.UpdateOrder(order);
            return RedirectToAction(nameof(Details), new { id });
        }
        public IEnumerable<Order> GetAllOrders(bool trackChanges)
{
    return _serviceManager.OrderService.GetAllOrders(trackChanges);
}


        // Fatura olu�turma (Dummy i�lem, PDF entegrasyonu eklenebilir)
        public IActionResult GenerateInvoice(int id)
        {
            var order = _serviceManager.OrderService.GetOrderById(id, false);
            if (order == null)
                return NotFound("Sipari� bulunamad�.");

            ViewBag.InvoiceMessage = $"Fatura olu�turuldu: Sipari� #{order.OrderId}, Toplam: {order.TotalPrice}";
            return View(order);
        }

        // �deme durumunu kontrol etme
        public IActionResult CheckPaymentStatus(int id)
        {
            var order = _serviceManager.OrderService.GetOrderById(id, false);
            if (order == null)
                return NotFound("Sipari� bulunamad�.");

            ViewBag.PaymentStatus = order.Payments.Any() ? "�deme al�nd�" : "�deme al�nmad�";
            return View(order);
        }

        // Sipari�i iptal etme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelOrder(int id)
        {
            var order = _serviceManager.OrderService.GetOrderById(id, true);
            if (order == null)
                return NotFound("Sipari� bulunamad�.");

            order.Status = OrderStatus.Cancelled;
            _serviceManager.OrderService.UpdateOrder(order);
            return RedirectToAction(nameof(Index));
        }
    }
}
