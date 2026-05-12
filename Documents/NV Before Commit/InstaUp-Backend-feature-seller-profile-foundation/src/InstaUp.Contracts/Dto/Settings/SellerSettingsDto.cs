namespace InstaUp.Contracts.Dto.Settings;

public class SellerSettingsDto
{
    public PaymentMethodsSettingsDto PaymentMethods { get; set; } = new();
    public DeliverySettingsDto DeliverySettings { get; set; } = new();
    public AutoRepliesSettingsDto AutoReplies { get; set; } = new();
    public NotificationSettingsDto NotificationSettings { get; set; } = new();
    public SecuritySettingsDto SecuritySettings { get; set; } = new();
}
