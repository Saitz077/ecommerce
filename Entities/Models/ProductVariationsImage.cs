using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class ProductVariationImage
    {
        [Key]
        public int ProductVariationImageId { get; set; }

        [ForeignKey("ProductVariation")]
        [Required]
        public int VariationId { get; set; }

        [ForeignKey("ProductImage")]
        [Required]
        public int ImageId { get; set; }

        // Navigation Properties
        public virtual ProductVariation ProductVariation { get; set; }
        public virtual ProductImage ProductImage { get; set; }
    }
}
