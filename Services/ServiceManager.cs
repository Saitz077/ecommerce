using Services.Contracts;

namespace Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly ICartService _cartService;
        private readonly ICartItemService _cartItemService;
        private readonly ICategoryService _categoryService;
        private readonly IDiscountService _discountService;
        private readonly IOrderService _orderService;
        private readonly IOrderItemService _orderItemService;
        private readonly IPaymentService _paymentService;
        private readonly IPaymentMethodService _paymentMethodService;
        private readonly IProductService _productService;
        private readonly IProductImageService _productImageService;
        private readonly IProductVariationService _productVariationService;
        private readonly IReturnService _returnService;
        private readonly IReviewService _reviewService;
        private readonly IUserService _userService;
        private readonly IWishlistService _wishlistService;
       
        public ServiceManager(
            ICartService cartService,
            ICartItemService cartItemService,
            ICategoryService categoryService,
            IDiscountService discountService,
            IOrderService orderService,
            IOrderItemService orderItemService,
            IPaymentService paymentService,
            IPaymentMethodService paymentMethodService,
            IProductService productService,
            IProductImageService productImageService,
            IProductVariationService productVariationService,
            IReturnService returnService,
            IReviewService reviewService,
            IUserService userService,
            IWishlistService wishlistService)           
            
        {
            _cartService = cartService;
            _cartItemService = cartItemService;
            _categoryService = categoryService;
            _discountService = discountService;
            _orderService = orderService;
            _orderItemService = orderItemService;
            _paymentService = paymentService;
            _paymentMethodService = paymentMethodService;
            _productService = productService;
            _productImageService = productImageService;
            _productVariationService = productVariationService;
            _returnService = returnService;
            _reviewService = reviewService;
            _userService = userService;
            _wishlistService = wishlistService;
           
        }

        public ICartService CartService => _cartService;
        public ICartItemService CartItemService => _cartItemService;
        public ICategoryService CategoryService => _categoryService;
        public IDiscountService DiscountService => _discountService;
        public IOrderService OrderService => _orderService;
        public IOrderItemService OrderItemService => _orderItemService;
        public IPaymentService PaymentService => _paymentService;
        public IPaymentMethodService PaymentMethodService => _paymentMethodService;
        public IProductService ProductService => _productService;
        public IProductImageService ProductImageService => _productImageService;
        public IProductVariationService ProductVariationService => _productVariationService;
        public IReturnService ReturnService => _returnService;
        public IReviewService ReviewService => _reviewService;
        public IUserService UserService => _userService;
        public IWishlistService WishlistService => _wishlistService;

        
    }
}
