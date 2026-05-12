namespace InstaUp.Contracts.Dto.Settings;

public class DeliverySettingsDto
{
    public string? City { get; set; }
    public decimal DeliveryPrice { get; set; }
    public string? CourierType { get; set; }
    public bool CourierEnabled { get; set; }
    public string? Notes { get; set; }
}
