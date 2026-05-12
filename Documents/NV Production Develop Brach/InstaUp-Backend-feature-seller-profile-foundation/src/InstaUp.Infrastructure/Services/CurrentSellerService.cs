using InstaUp.Application.Services;
using InstaUp.Contracts.Dto.Settings;
using InstaUp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace InstaUp.Infrastructure.Services
{
    public sealed class CurrentSellerService(
        InstaUpDbContext dbContext,
        ICurrentUserService currentUserService) : ICurrentSellerService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public async Task<Seller> GetCurrentSellerAsync(CancellationToken cancellationToken = default)
        {
            var seller = await GetCurrentSellerOrNullAsync(cancellationToken)
                ?? throw new UnauthorizedAccessException("Seller tapilmadi");

            return seller;
        }

        public async Task<Seller> GetOrCreateCurrentSellerAsync(CancellationToken cancellationToken = default)
        {
            var userId = currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new UnauthorizedAccessException("Istifadeci tapilmadi");
            }

            var seller = await dbContext.Sellers
                .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

            if (seller == null)
            {
                seller = CreateDefaultSeller(userId);
                dbContext.Sellers.Add(seller);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return seller;
        }

        public async Task<Seller?> GetCurrentSellerOrNullAsync(CancellationToken cancellationToken = default)
        {
            var userId = currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            return await dbContext.Sellers
                .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
        }

        private static Seller CreateDefaultSeller(string userId)
        {
            var defaultSettings = DefaultSellerSettings.Create();
            var settingsJson = JsonSerializer.Serialize(defaultSettings, JsonOptions);

            return new Seller
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                PlanTier = "starter",
                InstagramConnected = false,
                SettingsJson = settingsJson,
                TokenStatus = "missing",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
