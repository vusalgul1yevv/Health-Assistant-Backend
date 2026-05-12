namespace InstaUp.Contracts.Dto.Settings;

public class NotificationSettingsDto
{
    public bool NewDm { get; set; } = true;
    public bool HotCustomer { get; set; } = true;
    public bool NewOrder { get; set; } = true;
    public bool StockEmpty { get; set; } = true;
    public bool PaymentCompleted { get; set; } = true;
}
