using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class ProductImage
    {
        [Key]
        public int ImageId { get; set; }

        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; }

        public bool IsPrimary { get; set; } = false; // Varsayılan olarak birincil değil

        [MaxLength(255)]
        public string AltText { get; set; } = "Default Alt Text"; // Resim açıklaması (SEO ve erişilebilirlik)

        [Required]
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual Product Product { get; set; }
    }
}
