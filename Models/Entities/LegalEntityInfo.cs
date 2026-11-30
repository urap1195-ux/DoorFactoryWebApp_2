using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class LegalEntityInfo
    {
        [Key]
        public int LegalEntityInfoId { get; set; }

        [ForeignKey(nameof(Client))]
        public int ClientId { get; set; }

        [Required]
        [StringLength(12)]
        [Display(Name = "ИНН клиента")]
        public string INN { get; set; } = string.Empty;

        [Required]
        [StringLength(9)]
        [Display(Name = "КПП клиента")]
        public string KPP { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        [Display(Name = "ОГРН клиента")]
        public string OGRN { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Адрес регистрации")]
        public string LegalAddress { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "ФИО директора")]
        public string? DirectorName { get; set; }

        public virtual Client Client { get; set; } = null!;
    }
}