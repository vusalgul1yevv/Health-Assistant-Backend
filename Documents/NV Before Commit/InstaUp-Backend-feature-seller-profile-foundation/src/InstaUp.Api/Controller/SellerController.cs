using InstaUp.Application.Services;
using InstaUp.Contracts.Dto.Profiles;
using InstaUp.Contracts.Dto.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InstaUp.Api.Controller
{
    [ApiController]
    [Route("api")]
    [Authorize(Roles = "Seller")]
    public sealed class SellerController(ISellerService sellerService) : ControllerBase
    {
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
            => Ok(await sellerService.GetProfileAsync());

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDto request)
            => Ok(await sellerService.UpdateProfileAsync(request));

        [HttpGet("seller/settings")]
        public async Task<IActionResult> GetSettings()
            => Ok(await sellerService.GetSettingsAsync());

        [HttpPut("seller/settings")]
        public async Task<IActionResult> UpdateSettings([FromBody] SellerSettingsDto request)
            => Ok(await sellerService.UpdateSettingsAsync(request));

        [HttpGet("seller/instagram/status")]
        public async Task<IActionResult> GetInstagramStatus()
            => Ok(await sellerService.GetInstagramStatusAsync());

        [HttpGet("seller/payment-methods")]
        public async Task<IActionResult> GetPaymentMethods()
            => Ok(await sellerService.GetPaymentMethodsAsync());

        [HttpPut("seller/payment-methods")]
        public async Task<IActionResult> UpdatePaymentMethods([FromBody] PaymentMethodsSettingsDto request)
            => Ok(await sellerService.UpdatePaymentMethodsAsync(request));

        [HttpGet("seller/delivery-settings")]
        public async Task<IActionResult> GetDeliverySettings()
            => Ok(await sellerService.GetDeliverySettingsAsync());

        [HttpPut("seller/delivery-settings")]
        public async Task<IActionResult> UpdateDeliverySettings([FromBody] DeliverySettingsDto request)
            => Ok(await sellerService.UpdateDeliverySettingsAsync(request));

        [HttpGet("seller/auto-replies")]
        public async Task<IActionResult> GetAutoReplies()
            => Ok(await sellerService.GetAutoRepliesAsync());

        [HttpPut("seller/auto-replies")]
        public async Task<IActionResult> UpdateAutoReplies([FromBody] AutoRepliesSettingsDto request)
            => Ok(await sellerService.UpdateAutoRepliesAsync(request));

        [HttpGet("seller/notification-settings")]
        public async Task<IActionResult> GetNotificationSettings()
            => Ok(await sellerService.GetNotificationSettingsAsync());

        [HttpPut("seller/notification-settings")]
        public async Task<IActionResult> UpdateNotificationSettings([FromBody] NotificationSettingsDto request)
            => Ok(await sellerService.UpdateNotificationSettingsAsync(request));
    }
}
