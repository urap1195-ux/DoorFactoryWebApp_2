using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Артикул обязателен")]
        [StringLength(50, ErrorMessage = "Артикул не может превышать 50 символов")]
        [Display(Name = "Артикул")]
        public string Article { get; set; } = string.Empty;

        [Required(ErrorMessage = "Наименование обязательно")]
        [StringLength(200, ErrorMessage = "Наименование не может превышать 200 символов")]
        [Display(Name = "Наименование")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Выберите категорию")]
        [Display(Name = "Категория")]
        public int ProductCategoryId { get; set; }
        [ForeignKey(nameof(ProductCategoryId))]
        public virtual ProductCategory? Category { get; set; }

        [Required(ErrorMessage = "Выберите тип")]
        [Display(Name = "Тип")]
        public int ProductTypeId { get; set; }
        [ForeignKey(nameof(ProductTypeId))]
        public virtual ProductType? Type { get; set; }

        [Required(ErrorMessage = "Выберите единицу измерения")]
        [Display(Name = "Единица измерения")]
        public int UnitId { get; set; }
        [ForeignKey(nameof(UnitId))]
        public virtual Unit? Unit { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Required(ErrorMessage = "Цена обязательна")]
        [Display(Name = "Цена за единицу")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Ширина (мм)")]
        public decimal? Width { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Высота (мм)")]
        public decimal? Height { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Глубина/Толщина (мм)")]
        public decimal? Depth { get; set; }

        [Display(Name = "Дополнительные параметры (JSON)")]
        [StringLength(1000)]
        public string? ParametersJson { get; set; }

        [Display(Name = "Описание")]
        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Display(Name = "Изображение")]
        [StringLength(255)]
        public string? ImagePath { get; set; }

        // Связь с материалами
        public virtual ICollection<ProductMaterial>? ProductMaterials { get; set; }
    }
}