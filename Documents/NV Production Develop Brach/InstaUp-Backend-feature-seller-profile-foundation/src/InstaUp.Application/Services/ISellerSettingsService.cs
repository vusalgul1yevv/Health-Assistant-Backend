using InstaUp.Contracts.Dto.Instagram;
using InstaUp.Contracts.Dto.Profiles;
using InstaUp.Contracts.Dto.Settings;

namespace InstaUp.Application.Services;

public interface ISellerService
{
    Task<ProfileResponseDto> GetProfileAsync();
    Task<ProfileResponseDto> UpdateProfileAsync(UpdateProfileRequestDto request);

    Task<SellerSettingsDto> GetSettingsAsync();
    Task<SellerSettingsDto> UpdateSettingsAsync(SellerSettingsDto request);

    Task<InstagramStatusDto> GetInstagramStatusAsync();

    Task<PaymentMethodsSettingsDto> GetPaymentMethodsAsync();
    Task<PaymentMethodsSettingsDto> UpdatePaymentMethodsAsync(PaymentMethodsSettingsDto request);

    Task<DeliverySettingsDto> GetDeliverySettingsAsync();
    Task<DeliverySettingsDto> UpdateDeliverySettingsAsync(DeliverySettingsDto request);

    Task<AutoRepliesSettingsDto> GetAutoRepliesAsync();
    Task<AutoRepliesSettingsDto> UpdateAutoRepliesAsync(AutoRepliesSettingsDto request);

    Task<NotificationSettingsDto> GetNotificationSettingsAsync();
    Task<NotificationSettingsDto> UpdateNotificationSettingsAsync(NotificationSettingsDto request);
}
