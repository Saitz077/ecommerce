using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } // Kategori adı (zorunlu ve maksimum 100 karakter)

        [MaxLength(500)]
        public string Description { get; set; } // Opsiyonel açıklama

        [ForeignKey("ParentCategory")]
        public int? ParentId { get; set; } // Üst kategori (opsiyonel)

        // Navigation Properties
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

        public virtual Category ParentCategory { get; set; } // Üst kategori
        public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>(); // Alt kategoriler
    }
}
