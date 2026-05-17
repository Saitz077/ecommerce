using Microsoft.AspNetCore.Mvc;
using Services.Contracts;

namespace EcomApp.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly ICartService _cartService;

        public CartSummaryViewComponent(ICartService cartService)
        {
            _cartService = cartService;
        }

        public IViewComponentResult Invoke(int userId)
        {
            // Kullanıcının sepetini veritabanından al
            var cart = _cartService.GetCartByUserId(userId, trackChanges: false);

            // Sepet boşsa 0 değerlerini döndür
            var cartSummary = new CartSummaryViewModel
            {
                TotalItems = cart?.CartItems.Sum(item => item.Quantity) ?? 0,
                TotalPrice = cart?.TotalPrice ?? 0
            };

            return View(cartSummary);
        }
    }

    public class CartSummaryViewModel
    {
        public int TotalItems { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
/*<div class="cart-summary">
    <a href="/Cart" class="cart-summary-link">
        <span class="cart-summary-items">Items: @Model.TotalItems</span>
        <span class="cart-summary-total">Total: @Model.TotalPrice.ToString("C")</span>
    </a>
</div>
@await Component.InvokeAsync("CartSummary", new { userId = 1 }) <!-- Kullanıcı ID'yi parametre olarak geçin -->
*/