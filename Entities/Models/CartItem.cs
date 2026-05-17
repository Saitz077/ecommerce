using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        [Required]
        [ForeignKey("Cart")]
        public int CartId { get; set; }

        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [ForeignKey("ProductVariation")]
        public int? VariationId { get; set; } // Bazı ürünlerde varyasyon olmayabilir

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; } // Minimum 1

        [Required]
        public DateTime AddedAt { get; set; } = DateTime.UtcNow; // Varsayılan olarak eklenme tarihi

        // Navigation Properties
        public virtual Cart Cart { get; set; }
        public virtual Product Product { get; set; }
        public virtual ProductVariation ProductVariation { get; set; }
    }
}
