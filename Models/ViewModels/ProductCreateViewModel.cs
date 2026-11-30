using System.Collections.Generic;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Models.ViewModels
{
    /// <summary>
    /// ViewModel для создания продукта с составом (материалами).
    /// Наследуется от Product, чтобы не дублировать поля.
    /// </summary>
    public class ProductCreateViewModel : Product
    {
        public List<ProductMaterialInputViewModel> Materials { get; set; } = new();
    }
}