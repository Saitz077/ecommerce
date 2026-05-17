using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Entities.Models
{
    public class PaymentMethod
    {
        [Key]
        [MaxLength(50)]
        public string PaymentMethodId { get; set; } // Ödeme yöntemi kimliği (ör. "CREDIT_CARD")

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // Ödeme yöntemi adı (ör. "Credit Card")

        [MaxLength(500)]
        public string Description { get; set; } // Açıklama (ör. "Visa ve Mastercard desteklenir")

        [Required]
        public bool IsActive { get; set; } = true; // Varsayılan olarak aktif

        // Navigation Properties
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
