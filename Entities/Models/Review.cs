using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; } // Değerlendirme 1-5 arası olmalı

        [MaxLength(1000)]
        public string Comment { get; set; } // Maksimum 1000 karakterlik yorum

        public DateTime CreatedAt { get; set; }
        [Required]
        public bool IsApproved { get; set; } = false; // Varsayılan olarak onaylanmamış

        // Navigation Properties
        public virtual Product Product { get; set; }
        public virtual User User { get; set; }
    }
}
