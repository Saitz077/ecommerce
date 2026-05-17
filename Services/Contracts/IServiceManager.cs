using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IServiceManager
    {
         ICartService CartService { get; }
        ICartItemService CartItemService { get; }
        ICategoryService CategoryService { get; }
        IDiscountService DiscountService { get; }
        IOrderService OrderService { get; }
        IOrderItemService OrderItemService { get; }
        IPaymentService PaymentService { get; }
        IPaymentMethodService PaymentMethodService { get; }
        IProductService ProductService { get; }
        IProductImageService ProductImageService { get; }
        IProductVariationService ProductVariationService { get; }
        IReturnService ReturnService { get; }
        IReviewService ReviewService { get; }
        IUserService UserService { get; }
        IWishlistService WishlistService { get; }
      
    }
}
