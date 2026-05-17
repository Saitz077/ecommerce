using Repositories.Contracts;
using Repositories;
namespace Repositories
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _context;

        private IProductRepository? _productRepository;
        private ICategoryRepository? _categoryRepository;
        private IOrderRepository? _orderRepository;
        private IOrderItemRepository? _orderItemRepository;
        private IUserRepository? _userRepository;
        private ICartRepository? _cartRepository;
        private IReviewRepository? _reviewRepository;
        private IWishlistRepository? _wishlistRepository;
        private IDiscountRepository? _discountRepository;
        private IPaymentRepository? _paymentRepository;
        private IReturnRepository? _returnRepository;
        private IPaymentMethodRepository? _paymentMethodRepository;
        private ICartItemRepository? _cartItemRepository;
        private IProductImageRepository? _productImageRepository;
        private IProductVariationRepository? _productVariationRepository;

        public RepositoryManager(RepositoryContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context), "RepositoryContext null olamaz.");
        }

        public IProductRepository ProductRepository =>
            _productRepository ??= new ProductRepository(_context);

        public ICategoryRepository CategoryRepository =>
            _categoryRepository ??= new CategoryRepository(_context);

        public IOrderRepository OrderRepository =>
            _orderRepository ??= new OrderRepository(_context);

        public IOrderItemRepository OrderItemRepository =>
            _orderItemRepository ??= new OrderItemRepository(_context);

        public IUserRepository UserRepository =>
            _userRepository ??= new UserRepository(_context);

        public ICartRepository CartRepository =>
            _cartRepository ??= new CartRepository(_context);

        public IReviewRepository ReviewRepository =>
            _reviewRepository ??= new ReviewRepository(_context);

        public IWishlistRepository WishlistRepository =>
            _wishlistRepository ??= new WishlistRepository(_context);

        public IDiscountRepository DiscountRepository =>
            _discountRepository ??= new DiscountRepository(_context);

        public IPaymentRepository PaymentRepository =>
            _paymentRepository ??= new PaymentRepository(_context);
        public IPaymentMethodRepository PaymentMethodRepository =>
            _paymentMethodRepository ??= new PaymentMethodRepository(_context);
        public ICartItemRepository CartItemRepository =>
           _cartItemRepository ??= new CartItemRepository(_context);
        public IReturnRepository ReturnRepository =>
            _returnRepository ??= new ReturnRepository(_context);

        public IProductImageRepository ProductImageRepository =>
            _productImageRepository ??= new ProductImageRepository(_context);


        public IProductVariationRepository ProductVariationRepository =>
            _productVariationRepository ??= new ProductVariationRepository(_context);

        public void Save()
        {
            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // Hata yönetimi için gerekli işlemler yapılabilir.
                throw new InvalidOperationException("Değişiklikler kaydedilirken bir hata oluştu.", ex);
            }
        }
    }
}
