using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class Return
    {
        [Key]
        public int ReturnId { get; set; }

        [Required]
        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

       
        [Required]
        public ReturnStatus ReturnStatus { get; set; } = ReturnStatus.None;// Örn: "Pending", "Completed", "Rejected"

        [MaxLength(500)]
        public string ReturnReason { get; set; } // İade sebebi

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Return quantity must be at least 1")]
        public int ReturnQuantity { get; set; } // İade edilen miktar

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Return cost must be non-negative")]
        public decimal ReturnCost { get; set; } // İade bedeli

        [Required]
        public DateTime ReturnDate { get; set; } = DateTime.UtcNow; // Varsayılan olarak mevcut tarih

        // Navigation Properties
        public virtual Order Order { get; set; }
        public virtual User User { get; set; }
        public virtual Product Product { get; set; }
    }

}
