using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class MaterialVariant
    {
        [Key]
        public int MaterialVariantId { get; set; }

        [Required(ErrorMessage = "Наименование варианта обязательно")]
        [StringLength(200, ErrorMessage = "Наименование не может превышать 200 символов")]
        [Display(Name = "Наименование материала")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Артикул")]
        public string? Article { get; set; }

        [StringLength(100)]
        [Display(Name = "Характеристики")]
        public string? Specification { get; set; }

        [StringLength(500)]
        [Display(Name = "Дополнительные свойства (JSON)")]
        public string? PropertiesJson { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Цена за единицу")]
        public decimal Price { get; set; }

        [Display(Name = "Общее количество на складе")]
        public decimal StockQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Общая стоимость")]
        public decimal TotalCost { get; set; }

        [Display(Name = "Минимальный остаток")]
        public int? MinStockQuantity { get; set; }

        [StringLength(100)]
        [Display(Name = "Место хранения")]
        public string? StorageLocation { get; set; }

        [StringLength(500)]
        [Display(Name = "Примечания")]
        public string? Notes { get; set; }

        // Связи
        [Required(ErrorMessage = "Выберите тип материала")]
        [Display(Name = "Тип материала")]
        public int MaterialTypeId { get; set; }
        [ForeignKey(nameof(MaterialTypeId))]
        public virtual MaterialType? MaterialType { get; set; }

        [Display(Name = "Поставщик")]
        public int? SupplierId { get; set; }
        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier? Supplier { get; set; }

        [Display(Name = "Изготовитель")]
        public int? ManufacturerId { get; set; }
        [ForeignKey(nameof(ManufacturerId))]
        public virtual Manufacturer? Manufacturer { get; set; }

        [Display(Name = "Секция склада")]
        public int? WarehouseSectionId { get; set; }
        [ForeignKey(nameof(WarehouseSectionId))]
        public virtual WarehouseSection? WarehouseSection { get; set; }

        // Коллекции
        public virtual ICollection<MaterialMovement>? Movements { get; set; }
        public virtual ICollection<OrderMaterial>? OrderMaterials { get; set; }

        [Display(Name = "Создан из движения")]
        public int? CreatedFromMovementId { get; set; }
        [ForeignKey(nameof(CreatedFromMovementId))]
        public virtual MaterialMovement? CreatedFromMovement { get; set; }

        public virtual ICollection<ProductMaterial>? ProductMaterials { get; set; }
    }
}