using System;

namespace Repositories.Contracts
{
    public interface IRepositoryManager
    {
        IProductRepository ProductRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        IOrderRepository OrderRepository { get; }
        IOrderItemRepository OrderItemRepository { get; }
        IUserRepository UserRepository { get; }
        ICartRepository CartRepository { get; }
        IReviewRepository ReviewRepository { get; }
        IProductImageRepository ProductImageRepository { get; }
        IProductVariationRepository ProductVariationRepository { get; }
        IWishlistRepository WishlistRepository { get; }
        IDiscountRepository DiscountRepository { get; }
        IPaymentRepository PaymentRepository { get; }
        IPaymentMethodRepository PaymentMethodRepository { get; }
        IReturnRepository ReturnRepository { get; }
        ICartItemRepository CartItemRepository { get; }

        void Save();
    }
}
