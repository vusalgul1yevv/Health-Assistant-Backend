using FluentValidation.TestHelper;
using InstaUp.Application.Validator.AbstractValidator.Settings;
using InstaUp.Contracts.Dto.Settings;

namespace InstaUp.UnitTests;

public sealed class SettingsValidationTests
{
    private readonly PaymentMethodsSettingsValidator _paymentValidator = new();
    private readonly DeliverySettingsValidator _deliveryValidator = new();
    private readonly AutoRepliesSettingsValidator _autoRepliesValidator = new();

    [Fact]
    public void PaymentMethods_ValidMethods_PassesValidation()
    {
        var dto = new PaymentMethodsSettingsDto
        {
            Enabled = ["cash_on_delivery", "m10"],
            Available = ["m10", "card_to_card", "cash_on_delivery", "milliON"]
        };

        var result = _paymentValidator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void PaymentMethods_InvalidMethod_FailsValidation()
    {
        var dto = new PaymentMethodsSettingsDto
        {
            Enabled = ["invalid_method"],
            Available = ["m10", "card_to_card", "cash_on_delivery", "milliON"]
        };

        var result = _paymentValidator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Enabled);
    }

    [Fact]
    public void PaymentMethods_DuplicateMethods_FailsValidation()
    {
        var dto = new PaymentMethodsSettingsDto
        {
            Enabled = ["cash_on_delivery", "cash_on_delivery"],
            Available = ["m10", "card_to_card", "cash_on_delivery", "milliON"]
        };

        var result = _paymentValidator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.Enabled);
    }

    [Fact]
    public void DeliverySettings_ValidPrice_PassesValidation()
    {
        var dto = new DeliverySettingsDto
        {
            City = "Baku",
            DeliveryPrice = 10.50m,
            CourierType = "Express",
            CourierEnabled = true,
            Notes = "Deliver to office"
        };

        var result = _deliveryValidator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DeliverySettings_NegativePrice_FailsValidation()
    {
        var dto = new DeliverySettingsDto
        {
            City = "Baku",
            DeliveryPrice = -5m,
            CourierType = "Express",
            CourierEnabled = true,
            Notes = "Deliver to office"
        };

        var result = _deliveryValidator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.DeliveryPrice);
    }

    [Fact]
    public void DeliverySettings_TooLongCity_FailsValidation()
    {
        var dto = new DeliverySettingsDto
        {
            City = new string('A', 101), // 101 characters
            DeliveryPrice = 10m,
            CourierType = "Express",
            CourierEnabled = true,
            Notes = "Deliver to office"
        };

        var result = _deliveryValidator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.City);
    }

    [Fact]
    public void AutoReplies_ValidReplies_PassesValidation()
    {
        var dto = new AutoRepliesSettingsDto
        {
            GreetingReply = "Hello! How can I help you?",
            PriceReply = "The price is $10",
            OutOfStockReply = "Currently out of stock",
            DeliveryReply = "Delivery available",
            OrderConfirmationReply = "Order confirmed"
        };

        var result = _autoRepliesValidator.TestValidate(dto);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void AutoReplies_TooLongGreeting_FailsValidation()
    {
        var dto = new AutoRepliesSettingsDto
        {
            GreetingReply = new string('A', 501), // 501 characters
            PriceReply = "The price is $10",
            OutOfStockReply = "Currently out of stock",
            DeliveryReply = "Delivery available",
            OrderConfirmationReply = "Order confirmed"
        };

        var result = _autoRepliesValidator.TestValidate(dto);
        result.ShouldHaveValidationErrorFor(x => x.GreetingReply);
    }
}
