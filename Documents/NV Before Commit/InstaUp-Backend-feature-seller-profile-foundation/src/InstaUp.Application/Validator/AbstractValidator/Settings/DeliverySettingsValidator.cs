using FluentValidation;
using InstaUp.Contracts.Dto.Settings;

namespace InstaUp.Application.Validator.AbstractValidator.Settings;

public class DeliverySettingsValidator : AbstractValidator<DeliverySettingsDto>
{
    public DeliverySettingsValidator()
    {
        RuleFor(x => x.DeliveryPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Çatdırılma qiyməti mənfi ola bilməz");

        RuleFor(x => x.City)
            .MaximumLength(100)
            .WithMessage("Şəhər adı maksimum 100 simvol ola bilər");

        RuleFor(x => x.CourierType)
            .MaximumLength(100)
            .WithMessage("Kuryer növü maksimum 100 simvol ola bilər");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Qeydlər maksimum 500 simvol ola bilər");
    }
}
