using Entities.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Entities.Models
{
    public class Discount
    {
        [Key]
        public int DiscountId { get; set; }

        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        public virtual Product Product { get; set; }

        [Required]
        public bool IsActive { get; set; } = true; // Varsayılan olarak aktif

        [MaxLength(50)]
        public string DiscountCode { get; set; } // İndirim kodu (Opsiyonel)

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Discount value must be greater than zero")]
        public decimal DiscountValue { get; set; } // İndirim miktarı

        [Required]
        public DiscountType DiscountType { get; set; } // İndirim tipi (yüzde/flat)

        [Required]
        public DateTime StartDate { get; set; } // Başlangıç tarihi

        [Required]
        public DateTime EndDate { get; set; } // Bitiş tarihi

        // User ile ilişki (opsiyonel olabilir)
        [ForeignKey("User")]
        public int? UserId { get; set; }

        public virtual User User { get; set; }
    }

}
