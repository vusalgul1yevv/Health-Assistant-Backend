using InstaUp.Application.Services;
using InstaUp.Contracts.Dto.Settings;
using InstaUp.Domain.Entities;
using InstaUp.Domain.Entities.Identity;
using InstaUp.Infrastructure.Persistence;
using InstaUp.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Text.Json;

namespace InstaUp.UnitTests;

public sealed class CurrentSellerServiceTests
{
    [Fact]
    public async Task GetOrCreateCurrentSellerAsync_WhenSellerMissing_CreatesDefaultSeller()
    {
        await using var db = await CreateDbContextAsync();
        var user = CreateUser();
        db.Set<AppUser>().Add(user);
        await db.SaveChangesAsync();

        var currentUserService = new Mock<ICurrentUserService>();
        currentUserService.Setup(x => x.UserId).Returns(user.Id);

        var service = new CurrentSellerService(db, currentUserService.Object);

        var result = await service.GetOrCreateCurrentSellerAsync();

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal("starter", result.PlanTier);
        Assert.False(result.InstagramConnected);
        Assert.Equal("missing", result.TokenStatus);
        
        var settings = JsonSerializer.Deserialize<SellerSettingsDto>(result.SettingsJson!, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        Assert.NotNull(settings);
        Assert.NotNull(settings!.PaymentMethods);
        Assert.Contains("cash_on_delivery", settings.PaymentMethods.Enabled);
    }

    [Fact]
    public async Task GetCurrentSellerAsync_WhenSellerExists_ReturnsSeller()
    {
        await using var db = await CreateDbContextAsync();
        var user = CreateUser();
        var seller = new Seller
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            PlanTier = "pro",
            InstagramConnected = true,
            SettingsJson = JsonSerializer.Serialize(DefaultSellerSettings.Create()),
            TokenStatus = "active"
        };

        db.Set<AppUser>().Add(user);
        db.Sellers.Add(seller);
        await db.SaveChangesAsync();

        var currentUserService = new Mock<ICurrentUserService>();
        currentUserService.Setup(x => x.UserId).Returns(user.Id);

        var service = new CurrentSellerService(db, currentUserService.Object);

        var result = await service.GetCurrentSellerAsync();

        Assert.Equal(seller.Id, result.Id);
        Assert.Equal("pro", result.PlanTier);
        Assert.True(result.InstagramConnected);
    }

    [Fact]
    public async Task GetCurrentSellerOrNullAsync_WhenNoUser_ReturnsNull()
    {
        await using var db = await CreateDbContextAsync();

        var currentUserService = new Mock<ICurrentUserService>();
        currentUserService.Setup(x => x.UserId).Returns((string?)null);

        var service = new CurrentSellerService(db, currentUserService.Object);

        var result = await service.GetCurrentSellerOrNullAsync();

        Assert.Null(result);
    }

    [Fact]
    public async Task GetCurrentSellerAsync_WhenNoSeller_ThrowsException()
    {
        await using var db = await CreateDbContextAsync();
        var user = CreateUser();
        db.Set<AppUser>().Add(user);
        await db.SaveChangesAsync();

        var currentUserService = new Mock<ICurrentUserService>();
        currentUserService.Setup(x => x.UserId).Returns(user.Id);

        var service = new CurrentSellerService(db, currentUserService.Object);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.GetCurrentSellerAsync());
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
}
