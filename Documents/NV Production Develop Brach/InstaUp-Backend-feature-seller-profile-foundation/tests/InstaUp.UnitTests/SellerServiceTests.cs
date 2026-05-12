using System.Text.Json;
using InstaUp.Api.Controller;
using InstaUp.Application.Services;
using InstaUp.Application.Validator;
using InstaUp.Contracts.Dto.Profiles;
using InstaUp.Contracts.Dto.Settings;
using InstaUp.Domain.Entities;
using InstaUp.Domain.Entities.Identity;
using InstaUp.Infrastructure.Persistence;
using InstaUp.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace InstaUp.UnitTests;

public sealed class SellerServiceTests
{
    [Fact]
    public async Task GetProfileAsync_WhenSellerMissing_CreatesSellerAndReturnsProfile()
    {
        await using var db = await CreateDbContextAsync();
        var user = CreateUser();
        db.Set<AppUser>().Add(user);
        await db.SaveChangesAsync();

        var service = CreateService(db, user);

        var result = await service.GetProfileAsync();

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.UserId);
        
        var seller = await db.Sellers.FirstOrDefaultAsync(s => s.UserId == user.Id);
        Assert.NotNull(seller);
    }

    [Fact]
    public async Task UpdateProfileAsync_DoesNotWriteBusinessNameToInstagramUsername()
    {
        await using var db = await CreateDbContextAsync();
        var user = CreateUser(firstName: "Old", lastName: "Owner");
        var seller = new Seller
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            InstagramUsername = "insta_shop",
            PlanTier = "starter",
            TokenStatus = "missing",
            SettingsJson = JsonSerializer.Serialize(DefaultSellerSettings.Create())
        };

        db.Set<AppUser>().Add(user);
        db.Sellers.Add(seller);
        await db.SaveChangesAsync();

        var service = CreateService(db, user);

        var result = await service.UpdateProfileAsync(new UpdateProfileRequestDto
        {
            BusinessName = "New Business Name",
            OwnerName = "New Owner"
        });

        Assert.Equal("insta_shop", seller.InstagramUsername);
        Assert.Equal("insta_shop", result.BusinessName);
    }

    [Fact]
    public async Task UpdateSettingsAsync_ReplacesNullSectionsWithDefaults()
    {
        await using var db = await CreateDbContextAsync();
        var user = CreateUser();
        var seller = new Seller
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            PlanTier = "starter",
            TokenStatus = "missing",
            SettingsJson = JsonSerializer.Serialize(DefaultSellerSettings.Create())
        };

        db.Set<AppUser>().Add(user);
        db.Sellers.Add(seller);
        await db.SaveChangesAsync();

        var service = CreateService(db, user);

        var result = await service.UpdateSettingsAsync(new SellerSettingsDto
        {
            PaymentMethods = null!,
            DeliverySettings = null!,
            AutoReplies = null!,
            NotificationSettings = null!,
            SecuritySettings = null!
        });

        Assert.NotNull(result.PaymentMethods);
        Assert.Contains("cash_on_delivery", result.PaymentMethods.Enabled);
        Assert.Contains("m10", result.PaymentMethods.Available);
        Assert.NotNull(result.AutoReplies);
        Assert.NotNull(result.PaymentMethods);

        var stored = JsonSerializer.Deserialize<SellerSettingsDto>(seller.SettingsJson!, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(stored);
        Assert.NotNull(stored!.PaymentMethods);
        Assert.NotNull(stored.AutoReplies);
    }

    [Fact]
    public void SellerController_IsRestrictedToSellerRole()
    {
        var authorize = typeof(SellerController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .Single();

        Assert.Equal("Seller", authorize.Roles);
    }

    private static SellerService CreateService(InstaUpDbContext db, AppUser user)
    {
        var userManager = MockUserManager<AppUser>();
        userManager.Setup(x => x.FindByIdAsync(user.Id)).ReturnsAsync(user);
        userManager.Setup(x => x.UpdateAsync(It.IsAny<AppUser>())).ReturnsAsync(IdentityResult.Success);

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.UserId).Returns(user.Id);
        currentUser.Setup(x => x.Roles).Returns(["Seller"]);
        currentUser.Setup(x => x.IsAuthenticated).Returns(true);

        var currentSellerService = new Mock<ICurrentSellerService>();
        currentSellerService.Setup(x => x.GetCurrentSellerAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((CancellationToken ct) =>
            {
                var seller = db.Sellers.FirstOrDefault(s => s.UserId == user.Id);
                if (seller == null)
                {
                    seller = new Seller
                    {
                        Id = Guid.NewGuid(),
                        UserId = user.Id,
                        PlanTier = "starter",
                        InstagramConnected = false,
                        SettingsJson = JsonSerializer.Serialize(DefaultSellerSettings.Create(), new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }),
                        TokenStatus = "missing",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    db.Sellers.Add(seller);
                    db.SaveChanges();
                }
                return seller;
            });

        return new SellerService(db, userManager.Object, currentSellerService.Object);
    }

    private static async Task<InstaUpDbContext> CreateDbContextAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<InstaUpDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new InstaUpDbContext(options);
        await db.Database.EnsureCreatedAsync();

        return db;
    }

    private static AppUser CreateUser(string id = "seller-1", string firstName = "Test", string lastName = "Seller")
    {
        return new AppUser
        {
            Id = id,
            UserName = $"{id}@test.local",
            NormalizedUserName = $"{id}@test.local".ToUpperInvariant(),
            Email = $"{id}@test.local",
            NormalizedEmail = $"{id}@test.local".ToUpperInvariant(),
            FirstName = firstName,
            LastName = lastName,
            RefreshToken = string.Empty,
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };
    }

    private static Mock<UserManager<TUser>> MockUserManager<TUser>() where TUser : class
    {
        var store = new Mock<IUserStore<TUser>>();
        return new Mock<UserManager<TUser>>(store.Object, null, null, null, null, null, null, null, null);
    }
}
