using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.ViewModels
{
    /// <summary>
    /// Одна строка состава продукции (материал + количество) для формы создания/редактирования.
    /// </summary>
    public class ProductMaterialInputViewModel
    {
        [Required(ErrorMessage = "Выберите материал")]
        [Display(Name = "Материал")]
        public int MaterialVariantId { get; set; }

        [Required(ErrorMessage = "Укажите количество")]
        [Range(0.01, 100000, ErrorMessage = "Количество должно быть больше нуля")]
        [Display(Name = "Количество на единицу")]
        public decimal Quantity { get; set; }

        [StringLength(500)]
        [Display(Name = "Примечание")]
        public string? Note { get; set; }
    }
}