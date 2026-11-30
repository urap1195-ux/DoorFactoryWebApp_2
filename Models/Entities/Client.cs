using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "ФИО/Полное наименование клиента")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Телефон клиента")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Эллектронная почта")]
        public string? Email { get; set; }

        [StringLength(200)]
        [Display(Name = "Адрес клиента")]
        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; }

        [Required]
        public ClientType ClientType { get; set; }

        // Навигационные свойства (один-к-одному)
        public virtual LegalEntityInfo? LegalEntityInfo { get; set; }
        public virtual SoleProprietorInfo? SoleProprietorInfo { get; set; }
        public virtual ICollection<Order>? Orders { get; set; }

    }
}