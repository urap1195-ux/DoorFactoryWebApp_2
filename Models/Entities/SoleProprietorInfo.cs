using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class SoleProprietorInfo
    {
        [Key]
        public int SoleProprietorInfoId { get; set; }

        [ForeignKey(nameof(Client))]
        public int ClientId { get; set; }

        [Required]
        [StringLength(12)]
        [Display(Name = "ИНН клиента")]
        public string INN { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        [Display(Name = "ОГРН клиента")]
        public string OGRNIP { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Адрес регистрации клиента")]
        public string RegistrationAddress { get; set; } = string.Empty;

        public virtual Client Client { get; set; } = null!;
    }
}