using FluentValidation;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Validators
{
    public class ClientCreateEditViewModelValidator : AbstractValidator<ClientCreateEditViewModel>
    {
        public ClientCreateEditViewModelValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("ФИО или наименование обязательно")
                .MaximumLength(100);

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Телефон обязателен")
                .MaximumLength(20);

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Некорректный email")
                .When(x => !string.IsNullOrEmpty(x.Email));

            RuleFor(x => x.ClientType)
                .IsInEnum().WithMessage("Неверный тип клиента");

            // Правила для юридического лица
            When(x => x.ClientType == ClientType.LegalEntity, () =>
            {
                RuleFor(x => x.INN)
                    .NotEmpty().WithMessage("ИНН обязателен для юр. лица")
                    .Length(10, 12).WithMessage("ИНН должен содержать 10 или 12 цифр");

                RuleFor(x => x.KPP)
                    .NotEmpty().WithMessage("КПП обязателен для юр. лица")
                    .Length(9).WithMessage("КПП должен содержать 9 цифр");

                RuleFor(x => x.OGRN)
                    .NotEmpty().WithMessage("ОГРН обязателен для юр. лица")
                    .Length(13, 15).WithMessage("ОГРН должен содержать 13 или 15 цифр");

                RuleFor(x => x.LegalAddress)
                    .NotEmpty().WithMessage("Юридический адрес обязателен для юр. лица")
                    .MaximumLength(200);
            });

            // Правила для ИП
            When(x => x.ClientType == ClientType.SoleProprietor, () =>
            {
                RuleFor(x => x.INN)
                    .NotEmpty().WithMessage("ИНН обязателен для ИП")
                    .Length(12).WithMessage("ИНН для ИП должен содержать 12 цифр");

                RuleFor(x => x.OGRNIP)
                    .NotEmpty().WithMessage("ОГРНИП обязателен для ИП")
                    .Length(15).WithMessage("ОГРНИП должен содержать 15 цифр");

                RuleFor(x => x.RegistrationAddress)
                    .NotEmpty().WithMessage("Адрес регистрации обязателен для ИП")
                    .MaximumLength(200);
            });
        }
    }
}