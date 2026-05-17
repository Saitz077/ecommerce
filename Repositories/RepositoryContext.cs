using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Entities.Config;

namespace Repositories
{
    public class RepositoryContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        // DbSet Tanımları
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductVariation> ProductVariations { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<ProductVariationImage> ProductVariationImages { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Return> Returns { get; set; }
        public DbSet<Review> Reviews { get; set; }
    //    public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }

        public RepositoryContext(DbContextOptions<RepositoryContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureProductRelations(modelBuilder);
            ConfigureOrderRelations(modelBuilder);
            ConfigureReturnRelations(modelBuilder);
            ConfigureCartRelations(modelBuilder);
            ConfigureWishlistRelations(modelBuilder);
            ConfigureCategoryRelations(modelBuilder);
            ConfigureDiscountRelations(modelBuilder);
            ConfigureReviewRelations(modelBuilder);
            ConfigurePaymentRelations(modelBuilder);

            base.OnModelCreating(modelBuilder);

            // Diğer yapılandırmalar
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.ApplyConfiguration(new IdentityRoleConfig());
        }

        // İlişkiler ve yapılandırmalar
        // İlişkiler ve yapılandırmalar
        private static void ConfigureProductRelations(ModelBuilder modelBuilder)
        {
            // Ürün ve Varyasyonlar
            modelBuilder.Entity<ProductVariation>()
                .HasOne(v => v.Product)
                .WithMany(p => p.ProductVariations)
                .HasForeignKey(v => v.ProductId);

            // Ürün Fotoğrafları
            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductId);

            // Ürün Varyasyonları İmage İlişkisi
            modelBuilder.Entity<ProductVariationImage>()
                .HasKey(pvi => pvi.ProductVariationImageId);

            modelBuilder.Entity<ProductVariationImage>()
                .HasOne(pvi => pvi.ProductVariation)
                .WithMany(pv => pv.ProductVariationImages)
                .HasForeignKey(pvi => pvi.VariationId)
                .OnDelete(DeleteBehavior.NoAction);
        }

        private static void ConfigureOrderRelations(ModelBuilder modelBuilder)
        {
            // Siparişler ve Kullanıcı
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId);

            // Sipariş Kalemleri
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.ProductVariation)
                .WithMany(pv => pv.OrderItems)
                .HasForeignKey(oi => oi.VariationId);
        }

        private static void ConfigureReturnRelations(ModelBuilder modelBuilder)
        {
            // İadeler
            modelBuilder.Entity<Return>()
                .HasOne(r => r.Order)
                .WithMany(o => o.Returns)
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Return>()
                .HasOne(r => r.User)
                .WithMany(u => u.Returns)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Return>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Returns)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.NoAction);
        }

        private static void ConfigureCartRelations(ModelBuilder modelBuilder)
        {
            // Sepet ve Kullanıcı
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.UserId);

            // Sepet Ürünleri
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.ProductVariation)
                .WithMany(pv => pv.CartItems)
                .HasForeignKey(ci => ci.VariationId);
        }

        private static void ConfigureWishlistRelations(ModelBuilder modelBuilder)
        {
            // Favori Listesi
            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.User)
                .WithMany(u => u.Wishlists)
                .HasForeignKey(w => w.UserId);

            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.Product)
                .WithMany(p => p.Wishlists)
                .HasForeignKey(w => w.ProductId);
        }

        private static void ConfigureCategoryRelations(ModelBuilder modelBuilder)
        {
            // Kategoriler ve Alt Kategoriler
            modelBuilder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(p => p.SubCategories)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private static void ConfigureDiscountRelations(ModelBuilder modelBuilder)
        {
            // İndirimler
            modelBuilder.Entity<Discount>()
                .HasOne(d => d.Product)
                .WithMany(p => p.Discounts)
                .HasForeignKey(d => d.ProductId);

            modelBuilder.Entity<Discount>()
                .HasOne(d => d.User)
                .WithMany(u => u.Discounts)
                .HasForeignKey(d => d.UserId);
        }

        private static void ConfigureReviewRelations(ModelBuilder modelBuilder)
        {
            // Yorumlar
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProductId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId);
        }

        private static void ConfigurePaymentRelations(ModelBuilder modelBuilder)
        {
            // Ödemeler
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.PaymentMethod)
                .WithMany(pm => pm.Payments)
                .HasForeignKey(p => p.PaymentMethodId);
        }
    }
}
