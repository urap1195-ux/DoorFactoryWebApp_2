using System;
using System.ComponentModel.DataAnnotations;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Models.ViewModels
{
    public class MaterialMovementCreateViewModel
    {
        // ОБЩИЕ ПОЛЯ ДЛЯ ДВИЖЕНИЯ
        [Required(ErrorMessage = "Выберите тип движения")]
        public MovementType MovementType { get; set; }

        [Required(ErrorMessage = "Укажите количество")]
        public decimal Quantity { get; set; }

        [Display(Name = "Цена за единицу")]
        public decimal? UnitPrice { get; set; }

        [Display(Name = "Общая стоимость")]
        public decimal? TotalCost { get; set; }

        [Display(Name = "Дата движения")]
        public DateTime? MovementDate { get; set; }

        [Display(Name = "Изготовитель")]
        public int? ManufacturerId { get; set; }

        [Display(Name = "Принял (кладовщик)")]
        public int? ReceivedByEmployeeId { get; set; }

        [Display(Name = "Отпустил (кладовщик)")]
        public int? ReleasedByEmployeeId { get; set; }

        [Display(Name = "Запросил")]
        public int? RequestedByEmployeeId { get; set; }

        [StringLength(500)]
        [Display(Name = "Примечания")]
        public string? Notes { get; set; }

        // ПОЛЯ ДЛЯ ВЫБОРА СУЩЕСТВУЮЩЕГО МАТЕРИАЛА
        [Display(Name = "Существующий материал")]
        public int? MaterialVariantId { get; set; }

        // ПОЛЯ ДЛЯ НОВОГО МАТЕРИАЛА
        [Display(Name = "Режим")]
        public bool IsNewMaterial { get; set; }

        [StringLength(200)]
        [Display(Name = "Наименование")]
        public string? NewName { get; set; }

        [StringLength(50)]
        [Display(Name = "Артикул")]
        public string? NewArticle { get; set; }

        [Display(Name = "Тип материала")]
        public int? NewMaterialTypeId { get; set; }

        [Display(Name = "Поставщик")]
        public int? NewSupplierId { get; set; }

        [Display(Name = "Изготовитель")]
        public int? NewManufacturerId { get; set; }

        [Display(Name = "Секция склада")]
        public int? NewWarehouseSectionId { get; set; }

        [Display(Name = "Цена за единицу")]
        public decimal? NewPrice { get; set; }

        [Display(Name = "Характеристики")]
        [StringLength(100)]
        public string? NewSpecification { get; set; }

        [Display(Name = "Минимальный остаток")]
        public int? NewMinStockQuantity { get; set; }

        [Display(Name = "Место хранения")]
        [StringLength(100)]
        public string? NewStorageLocation { get; set; }

        [Display(Name = "Примечания для материала")]
        [StringLength(500)]
        public string? NewNotes { get; set; }
    }
}