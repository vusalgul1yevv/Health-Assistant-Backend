using FluentValidation;
using InstaUp.Contracts.Dto.Settings;

namespace InstaUp.Application.Validator.AbstractValidator.Settings;

public class PaymentMethodsSettingsValidator : AbstractValidator<PaymentMethodsSettingsDto>
{
    private static readonly string[] AllowedMethods = ["m10", "card_to_card", "cash_on_delivery", "milliON"];

    public PaymentMethodsSettingsValidator()
    {
        RuleFor(x => x.Enabled)
            .Must(BeValidPaymentMethods)
            .WithMessage("Yalniz icazə verilen ödəmə metodlari qəbul olunur: m10, card_to_card, cash_on_delivery, milliON");

        RuleFor(x => x.Enabled)
            .Must(HaveNoDuplicates)
            .WithMessage("Dublikat ödəmə metodlari qəbul edilmir");

        RuleFor(x => x.Available)
            .Must(BeValidPaymentMethods)
            .WithMessage("Yalniz icazə verilen ödəmə metodlari qəbul olunur: m10, card_to_card, cash_on_delivery, milliON");
    }

    private static bool BeValidPaymentMethods(string[] methods)
    {
        if (methods == null) return true;
        
        return methods.All(method => AllowedMethods.Contains(method));
    }

    private static bool HaveNoDuplicates(string[] methods)
    {
        if (methods == null) return true;
        
        return methods.Distinct().Count() == methods.Length;
    }
}
