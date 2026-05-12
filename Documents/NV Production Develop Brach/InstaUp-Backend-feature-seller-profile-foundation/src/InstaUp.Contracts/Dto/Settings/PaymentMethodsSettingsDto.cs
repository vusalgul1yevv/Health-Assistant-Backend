namespace InstaUp.Contracts.Dto.Settings;

public class PaymentMethodsSettingsDto
{
    public string[] Enabled { get; set; } = [];
    public string[] Available { get; set; } = ["m10", "card_to_card", "cash_on_delivery", "milliON"];
}
