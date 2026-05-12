using FluentValidation;
using InstaUp.Contracts.Dto.Settings;

namespace InstaUp.Application.Validator.AbstractValidator.Settings;

public class AutoRepliesSettingsValidator : AbstractValidator<AutoRepliesSettingsDto>
{
    public AutoRepliesSettingsValidator()
    {
        RuleFor(x => x.GreetingReply)
            .MaximumLength(500)
            .WithMessage("Salam cavabı maksimum 500 simvol ola bilər");

        RuleFor(x => x.PriceReply)
            .MaximumLength(500)
            .WithMessage("Qiymət cavabı maksimum 500 simvol ola bilər");

        RuleFor(x => x.OutOfStockReply)
            .MaximumLength(500)
            .WithMessage("Stokda yoxdur cavabı maksimum 500 simvol ola bilər");

        RuleFor(x => x.DeliveryReply)
            .MaximumLength(500)
            .WithMessage("Çatdırılma cavabı maksimum 500 simvol ola bilər");

        RuleFor(x => x.OrderConfirmationReply)
            .MaximumLength(500)
            .WithMessage("Sifariş təsdiqi cavabı maksimum 500 simvol ola bilər");
    }
}
