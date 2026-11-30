using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class ProductMaterial
    {
        [Key]
        public int ProductMaterialId { get; set; }

        [Required]
        public int ProductId { get; set; }
        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;

        [Required]
        public int MaterialVariantId { get; set; }
        [ForeignKey(nameof(MaterialVariantId))]
        public virtual MaterialVariant MaterialVariant { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Количество на единицу продукции")]
        public decimal Quantity { get; set; }

        [StringLength(500)]
        [Display(Name = "Примечание")]
        public string? Note { get; set; }
    }
}