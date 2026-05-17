using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; } // Ödeme miktarı, 0'dan büyük olmalı

        [Required]
        [ForeignKey("PaymentMethod")]
        [MaxLength(50)]
        public string PaymentMethodId { get; set; } // Ödeme yöntemi ID

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow; // Varsayılan ödeme tarihi

        [Required]
        [MaxLength(100)]
        public string TransactionId { get; set; } // İşlem kimliği

        // Navigation Properties
        public virtual Order Order { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }
    }
}
