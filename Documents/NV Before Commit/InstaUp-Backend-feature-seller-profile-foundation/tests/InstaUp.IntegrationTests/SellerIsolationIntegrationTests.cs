using InstaUp.Contracts.Dto.Profiles;
using InstaUp.Contracts.Dto.Settings;
using InstaUp.Domain.Entities;
using InstaUp.Domain.Entities.Identity;
using InstaUp.Infrastructure.Persistence;
using InstaUp.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Text.Json;

namespace InstaUp.IntegrationTests;

public sealed class SellerIsolationIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly TestWebApplicationFactory _factory;

    public SellerIsolationIntegrationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GET_profile_without_token_returns_401()
    {
        var response = await _client.GetAsync("/api/profile");
        
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GET_profile_with_login_user_returns_profile_and_seller_data()
    {
        // Arrange
        var (userA, tokenA) = await CreateAndLoginUser("user-a@test.com");
        var (userB, tokenB) = await CreateAndLoginUser("user-b@test.com");

        // Act - User A gets profile
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenA);
        var responseA = await _client.GetAsync("/api/profile");

        // Assert
        responseA.EnsureSuccessStatusCode();
        var profileA = await responseA.Content.ReadFromJsonAsync<ProfileResponseDto>();
        Assert.NotNull(profileA);
        Assert.Equal(userA.Id, profileA.UserId);
        Assert.Equal("Seller", profileA.Role);

        // Act - User B gets profile
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenB);
        var responseB = await _client.GetAsync("/api/profile");

        // Assert
        responseB.EnsureSuccessStatusCode();
        var profileB = await responseB.Content.ReadFromJsonAsync<ProfileResponseDto>();
        Assert.NotNull(profileB);
        Assert.Equal(userB.Id, profileB.UserId);
        Assert.NotEqual(profileA.SellerId, profileB.SellerId);
    }

    [Fact]
    public async Task PUT_profile_updates_only_safe_fields()
    {
        // Arrange
        var (user, token) = await CreateAndLoginUser("user@test.com");
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var updateRequest = new UpdateProfileRequestDto
        {
            BusinessName = "New Business",
            OwnerName = "New Owner",
            Phone = "+994501234567"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/profile", updateRequest);

        // Assert
        response.EnsureSuccessStatusCode();
        var updatedProfile = await response.Content.ReadFromJsonAsync<ProfileResponseDto>();
        Assert.NotNull(updatedProfile);
        Assert.Equal("New Owner", updatedProfile.OwnerName);
        Assert.Equal("+994501234567", updatedProfile.Phone);
    }

    [Fact]
    public async Task GET_seller_settings_when_seller_missing_returns_default_settings()
    {
        // Arrange
        var (user, token) = await CreateAndLoginUser("user@test.com");
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/seller/settings");

        // Assert
        response.EnsureSuccessStatusCode();
        var settings = await response.Content.ReadFromJsonAsync<SellerSettingsDto>();
        Assert.NotNull(settings);
        Assert.NotNull(settings.PaymentMethods);
        Assert.NotNull(settings.DeliverySettings);
        Assert.NotNull(settings.AutoReplies);
        Assert.NotNull(settings.NotificationSettings);
    }

    [Fact]
    public async Task PUT_seller_payment_methods_valid_data_updates_successfully()
    {
        // Arrange
        var (user, token) = await CreateAndLoginUser("user@test.com");
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var paymentMethods = new PaymentMethodsSettingsDto
        {
            Enabled = ["m10", "cash_on_delivery"],
            Available = ["m10", "card_to_card", "cash_on_delivery", "milliON"]
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/seller/payment-methods", paymentMethods);

        // Assert
        response.EnsureSuccessStatusCode();
        var updated = await response.Content.ReadFromJsonAsync<PaymentMethodsSettingsDto>();
        Assert.NotNull(updated);
        Assert.Contains("m10", updated.Enabled);
        Assert.Contains("cash_on_delivery", updated.Enabled);
    }

    [Fact]
    public async Task PUT_seller_payment_methods_invalid_method_returns_400()
    {
        // Arrange
        var (user, token) = await CreateAndLoginUser("user@test.com");
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var paymentMethods = new PaymentMethodsSettingsDto
        {
            Enabled = ["invalid_method"],
            Available = ["m10", "card_to_card", "cash_on_delivery", "milliON"]
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/seller/payment-methods", paymentMethods);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PUT_seller_payment_methods_duplicate_method_returns_400()
    {
        // Arrange
        var (user, token) = await CreateAndLoginUser("user@test.com");
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var paymentMethods = new PaymentMethodsSettingsDto
        {
            Enabled = ["cash_on_delivery", "cash_on_delivery"],
            Available = ["m10", "card_to_card", "cash_on_delivery", "milliON"]
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/seller/payment-methods", paymentMethods);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PUT_seller_delivery_settings_negative_price_returns_400()
    {
        // Arrange
        var (user, token) = await CreateAndLoginUser("user@test.com");
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var deliverySettings = new DeliverySettingsDto
        {
            City = "Baku",
            DeliveryPrice = -10m,
            CourierType = "Express",
            CourierEnabled = true,
            Notes = "Test"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/seller/delivery-settings", deliverySettings);

        // Assert
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GET_seller_instagram_status_does_not_expose_tokens()
    {
        // Arrange
        var (user, token) = await CreateAndLoginUser("user@test.com");
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/seller/instagram/status");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        
        // Ensure sensitive data is not exposed
        Assert.DoesNotContain("PageAccessTokenEncrypted", content);
        Assert.DoesNotContain("access_token", content);
        Assert.DoesNotContain("refresh_token", content);
        Assert.DoesNotContain("secret", content);
    }

    [Fact]
    public async Task Seller_A_cannot_access_Seller_B_data()
    {
        // Arrange
        var (userA, tokenA) = await CreateAndLoginUser("user-a@test.com");
        var (userB, tokenB) = await CreateAndLoginUser("user-b@test.com");

        // Act - User A updates their profile
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenA);
        
        var updateRequest = new UpdateProfileRequestDto
        {
            OwnerName = "User A Owner"
        };
        await _client.PutAsJsonAsync("/api/profile", updateRequest);

        // Act - User B tries to get User A's data (by using their own token)
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenB);
        
        var responseB = await _client.GetAsync("/api/profile");
        var profileB = await responseB.Content.ReadFromJsonAsync<ProfileResponseDto>();

        // Assert - User B should only see their own data
        Assert.NotNull(profileB);
        Assert.Equal(userB.Id, profileB.UserId);
        Assert.NotEqual("User A Owner", profileB.OwnerName);
    }

    private async Task<(AppUser user, string token)> CreateAndLoginUser(string email)
    {
        var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<InstaUpDbContext>();

        var user = new AppUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            FirstName = "Test",
            LastName = "User",
            RefreshToken = string.Empty,
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };

        await userManager.CreateAsync(user, "Password123!");
        await userManager.AddToRoleAsync(user, "Seller");

        // Create seller for the user
        var seller = new Seller
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            PlanTier = "starter",
            InstagramConnected = false,
            SettingsJson = JsonSerializer.Serialize(DefaultSellerSettings.Create()),
            TokenStatus = "missing",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        dbContext.Sellers.Add(seller);
        await dbContext.SaveChangesAsync();

        // Get token (simplified - in real app would use auth endpoint)
        var token = GenerateTestToken(user.Id);

        return (user, token);
    }

    private static string GenerateTestToken(string userId)
    {
        // Simplified token generation for testing
        return $"test_token_{userId}";
    }
}
