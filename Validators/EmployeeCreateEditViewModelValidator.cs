using FluentValidation;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Validators
{
    public class EmployeeCreateEditViewModelValidator : AbstractValidator<EmployeeCreateEditViewModel>
    {
        public EmployeeCreateEditViewModelValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("ФИО обязательно")
                .MaximumLength(100);

            RuleFor(x => x.Position)
                .NotEmpty().WithMessage("Должность обязательна")
                .MaximumLength(50);

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Телефон обязателен")
                .MaximumLength(20);

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Некорректный email")
                .When(x => !string.IsNullOrEmpty(x.Email));

            RuleFor(x => x.HireDate)
                .NotEmpty().WithMessage("Дата найма обязательна");

            // Опциональные правила для личной информации (можно добавить, если нужно)
            RuleFor(x => x.PassportSeries)
                .Length(4).When(x => !string.IsNullOrEmpty(x.PassportSeries))
                .WithMessage("Серия паспорта должна содержать 4 цифры");

            RuleFor(x => x.PassportNumber)
                .Length(6).When(x => !string.IsNullOrEmpty(x.PassportNumber))
                .WithMessage("Номер паспорта должен содержать 6 цифр");

            RuleFor(x => x.INN)
                .Length(12).When(x => !string.IsNullOrEmpty(x.INN))
                .WithMessage("ИНН должен содержать 12 цифр");

            RuleFor(x => x.SNILS)
                .Length(11).When(x => !string.IsNullOrEmpty(x.SNILS))
                .WithMessage("СНИЛС должен содержать 11 цифр");
        }
    }
}