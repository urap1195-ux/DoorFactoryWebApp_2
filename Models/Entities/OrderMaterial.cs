using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class OrderMaterial
    {
        [Key]
        public int OrderMaterialId { get; set; }

        [Required]
        public int OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public virtual Order Order { get; set; } = null!;

        [Required]
        public int MaterialVariantId { get; set; }
        [ForeignKey(nameof(MaterialVariantId))]
        public virtual MaterialVariant MaterialVariant { get; set; } = null!;

        [Required]
        public int Quantity { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }
    }
}