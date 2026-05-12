using InstaUp.Application.Validator;
using InstaUp.Contracts.Dto.Instagram;
using InstaUp.Contracts.Dto.Profiles;
using InstaUp.Contracts.Dto.Settings;
using Microsoft.AspNetCore.Identity;

namespace InstaUp.Infrastructure.Services;

public sealed class SellerService(
    InstaUpDbContext dbContext,
    UserManager<AppUser> userManager,
    ICurrentSellerService currentSellerService) : ISellerService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task<ProfileResponseDto> GetProfileAsync()
    {
        var (seller, user) = await GetSellerWithUserAsync();
        return MapProfile(seller, user);
    }

    public async Task<ProfileResponseDto> UpdateProfileAsync(UpdateProfileRequestDto request)
    {
        var (seller, user) = await GetSellerWithUserAsync();

        if (!string.IsNullOrWhiteSpace(request.OwnerName))
        {
            var parts = request.OwnerName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            user.FirstName = parts[0];
            user.LastName = parts.Length > 1 ? parts[1] : user.LastName;
        }

        if (!string.IsNullOrWhiteSpace(request.Phone))
        {
            user.PhoneNumber = request.Phone.Trim();
        }

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new BadRequestException(string.Join(", ", result.Errors.Select(error => error.Description)));
        }

        seller.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();

        return MapProfile(seller, user);
    }

    public async Task<SellerSettingsDto> GetSettingsAsync()
    {
        var seller = await GetSellerAsync();
        return GetSettings(seller);
    }

    public async Task<SellerSettingsDto> UpdateSettingsAsync(SellerSettingsDto request)
    {
        var seller = await GetSellerAsync();
        var settings = NormalizeSettings(request);
        SetSettings(seller, settings);
        await dbContext.SaveChangesAsync();
        return settings;
    }

    public async Task<InstagramStatusDto> GetInstagramStatusAsync()
    {
        var seller = await GetSellerAsync();
        return MapInstagramStatus(seller);
    }

    public async Task<PaymentMethodsSettingsDto> GetPaymentMethodsAsync()
    {
        var settings = await GetSettingsAsync();
        return settings.PaymentMethods;
    }

    public async Task<PaymentMethodsSettingsDto> UpdatePaymentMethodsAsync(PaymentMethodsSettingsDto request)
    {
        var seller = await GetSellerAsync();
        var settings = GetSettings(seller);
        settings.PaymentMethods = request ?? DefaultSellerSettings.Create().PaymentMethods;
        SetSettings(seller, settings);
        await dbContext.SaveChangesAsync();
        return settings.PaymentMethods;
    }

    public async Task<DeliverySettingsDto> GetDeliverySettingsAsync()
    {
        var settings = await GetSettingsAsync();
        return settings.DeliverySettings;
    }

    public async Task<DeliverySettingsDto> UpdateDeliverySettingsAsync(DeliverySettingsDto request)
    {
        var seller = await GetSellerAsync();
        var settings = GetSettings(seller);
        settings.DeliverySettings = request ?? DefaultSellerSettings.Create().DeliverySettings;
        SetSettings(seller, settings);
        await dbContext.SaveChangesAsync();
        return settings.DeliverySettings;
    }

    public async Task<AutoRepliesSettingsDto> GetAutoRepliesAsync()
    {
        var settings = await GetSettingsAsync();
        return settings.AutoReplies;
    }

    public async Task<AutoRepliesSettingsDto> UpdateAutoRepliesAsync(AutoRepliesSettingsDto request)
    {
        var seller = await GetSellerAsync();
        var settings = GetSettings(seller);
        settings.AutoReplies = request ?? DefaultSellerSettings.Create().AutoReplies;
        SetSettings(seller, settings);
        await dbContext.SaveChangesAsync();
        return settings.AutoReplies;
    }

    public async Task<NotificationSettingsDto> GetNotificationSettingsAsync()
    {
        var settings = await GetSettingsAsync();
        return settings.NotificationSettings;
    }

    public async Task<NotificationSettingsDto> UpdateNotificationSettingsAsync(NotificationSettingsDto request)
    {
        var seller = await GetSellerAsync();
        var settings = GetSettings(seller);
        settings.NotificationSettings = request ?? DefaultSellerSettings.Create().NotificationSettings;
        SetSettings(seller, settings);
        await dbContext.SaveChangesAsync();
        return settings.NotificationSettings;
    }

    private async Task<(Seller Seller, AppUser User)> GetSellerWithUserAsync()
    {
        var seller = await currentSellerService.GetCurrentSellerAsync();
        var user = await userManager.FindByIdAsync(seller.UserId)
            ?? throw new NotFoundException("Istifadeci tapilmadi");

        return (seller, user);
    }

    private async Task<Seller> GetSellerAsync()
    {
        return await currentSellerService.GetCurrentSellerAsync();
    }

    private static SellerSettingsDto GetSettings(Seller seller)
    {
        if (string.IsNullOrWhiteSpace(seller.SettingsJson))
        {
            return DefaultSellerSettings.Create();
        }

        try
        {
            return NormalizeSettings(JsonSerializer.Deserialize<SellerSettingsDto>(seller.SettingsJson, JsonOptions));
        }
        catch (JsonException)
        {
            return DefaultSellerSettings.Create();
        }
    }

    private static void SetSettings(Seller seller, SellerSettingsDto settings)
    {
        seller.SettingsJson = JsonSerializer.Serialize(NormalizeSettings(settings), JsonOptions);
        seller.UpdatedAt = DateTime.UtcNow;
    }

    private static SellerSettingsDto NormalizeSettings(SellerSettingsDto? settings)
    {
        var defaults = DefaultSellerSettings.Create();

        if (settings == null)
        {
            return defaults;
        }

        settings.PaymentMethods ??= defaults.PaymentMethods;
        settings.DeliverySettings ??= defaults.DeliverySettings;
        settings.AutoReplies ??= defaults.AutoReplies;
        settings.NotificationSettings ??= defaults.NotificationSettings;
        settings.SecuritySettings ??= defaults.SecuritySettings;

        return settings;
    }

    private static ProfileResponseDto MapProfile(Seller seller, AppUser user)
    {
        return new ProfileResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            Role = "Seller",
            SellerId = seller.Id,
            BusinessName = seller.InstagramUsername,
            OwnerName = $"{user.FirstName} {user.LastName}".Trim(),
            Phone = user.PhoneNumber,
            PlanTier = seller.PlanTier,
            Instagram = MapInstagramStatus(seller),
            Summary = new ProfileSummaryDto
            {
                TotalOrders = 0,
                TotalRevenue = 0,
                ConversionRate = 0
            },
            CreatedAt = seller.CreatedAt,
            UpdatedAt = seller.UpdatedAt
        };
    }

    private static InstagramStatusDto MapInstagramStatus(Seller seller)
    {
        return new InstagramStatusDto
        {
            Connected = seller.InstagramConnected,
            Status = seller.InstagramConnected ? "connected" : "not_connected",
            InstagramUsername = seller.InstagramUsername,
            InstagramId = seller.InstagramId,
            AccountType = seller.InstagramAccountType,
            TokenStatus = seller.TokenStatus ?? "missing",
            Permissions = ReadPermissions(seller.InstagramPermissions)
        };
    }

    private static string[] ReadPermissions(string? permissionsJson)
    {
        if (string.IsNullOrWhiteSpace(permissionsJson))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<string[]>(permissionsJson, JsonOptions) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
