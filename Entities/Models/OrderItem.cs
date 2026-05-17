using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        [Required]
        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [ForeignKey("ProductVariation")]
        public int? VariationId { get; set; } // Nullable: Bazı ürünlerin varyasyonu olmayabilir

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } // Minimum 1 olmalı

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }

        [Required]
        public ReturnStatus ReturnStatus { get; set; } = ReturnStatus.None;

        // Navigation Properties
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
        public virtual ProductVariation ProductVariation { get; set; }
    }
    
}
