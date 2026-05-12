namespace InstaUp.Contracts.Dto.Settings;

public static class DefaultSellerSettings
{
    public static SellerSettingsDto Create()
    {
        return new SellerSettingsDto
        {
            PaymentMethods = new PaymentMethodsSettingsDto
            {
                Enabled = ["cash_on_delivery"],
                Available = ["m10", "card_to_card", "cash_on_delivery", "milliON"]
            },
            DeliverySettings = new DeliverySettingsDto
            {
                City = "",
                DeliveryPrice = 0,
                CourierType = "",
                CourierEnabled = false,
                Notes = ""
            },
            AutoReplies = new AutoRepliesSettingsDto
            {
                GreetingReply = "",
                PriceReply = "",
                OutOfStockReply = "",
                DeliveryReply = "",
                OrderConfirmationReply = ""
            },
            NotificationSettings = new NotificationSettingsDto
            {
                NewDm = true,
                HotCustomer = true,
                NewOrder = true,
                StockEmpty = true,
                PaymentCompleted = true
            },
            SecuritySettings = new SecuritySettingsDto()
        };
    }
}