using System.Security.Cryptography;
using System.Text;
using InstaUp.Application.Services;
using InstaUp.Application.Validator;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.Domain.Entities;
using InstaUp.Domain.Entities.Identity;
using InstaUp.Infrastructure;
using InstaUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace InstaUp.Infrastructure.Services
{
    public class InstagramOAuthService(
        IInstagramOAuthClient instagramClient,
        IInstagramBusinessService instagramBusinessService,
        UserManager<AppUser> userManager,
        IDistributedCache cache,
        InstaUpDbContext dbContext,
        ITokenEncryptionService tokenEncryption) : IInstagramOAuthService
    {
        private const string StateKeyPrefix = "instagram:state:";
        private const string OneTimeCodeKeyPrefix = "instagram:otc:";
        private const int StateTtlMinutes = 10;
        private const int OneTimeCodeTtlMinutes = 5;

        public async Task<InstagramConnectRedirectResponse> GenerateConnectUrlAsync(string userId, InstagramConnectRequest request)
        {
            // Generate secure random state and one-time code
            var state = GenerateSecureState();
            var oneTimeCode = GenerateSecureState();
            
            // Store state with user ID and permissions
            var stateData = new
            {
                UserId = userId,
                RequiredPermissions = request.RequiredPermissions,
                FacebookPageId = request.FacebookPageId,
                Timestamp = DateTime.UtcNow,
                OneTimeCode = oneTimeCode
            };
            
            var stateJson = System.Text.Json.JsonSerializer.Serialize(stateData);
            var hashedState = SecurityHelper.HashCode(state);
            
            // Store hashed state in cache
            await cache.SetStringAsync($"{StateKeyPrefix}{hashedState}", stateJson, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(StateTtlMinutes)
            });

            // Store one-time code for mobile/frontend exchange
            await cache.SetStringAsync($"{OneTimeCodeKeyPrefix}{oneTimeCode}", hashedState, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(OneTimeCodeTtlMinutes)
            });

            // Build Instagram auth URL with required permissions
            var scopes = string.Join(",", request.RequiredPermissions);
            var authUrl = $"{Configuration.InstagramAuthUrl}?" +
                           $"client_id={Configuration.InstagramClientId}&" +
                           $"redirect_uri={Uri.EscapeDataString(Configuration.InstagramRedirectUri)}&" +
                           $"scope={scopes}&" +
                           $"response_type=code&" +
                           $"state={hashedState}";

            return new InstagramConnectRedirectResponse(authUrl, hashedState, oneTimeCode);
        }

        public async Task<InstagramConnectResult> HandleConnectCallbackAsync(InstagramConnectCallbackRequest request)
        {
            // Handle errors
            if (!string.IsNullOrEmpty(request.Error))
            {
                throw new BadRequestException($"Instagram OAuth error: {request.Error} - {request.ErrorDescription}");
            }

            // Validate required parameters
            if (string.IsNullOrEmpty(request.Code) || string.IsNullOrEmpty(request.State))
            {
                throw new BadRequestException("Missing required parameters: code and state");
            }

            // Validate state
            var stateData = await ValidateStateAsync(request.State);
            if (stateData == null)
            {
                throw new BadRequestException("Invalid or expired state");
            }

            try
            {
                // Exchange code for access token
                var tokenRequest = new InstagramTokenRequest(
                    Configuration.InstagramClientId,
                    Configuration.InstagramClientSecret,
                    "authorization_code",
                    Configuration.InstagramRedirectUri,
                    request.Code
                );

                var tokenResponse = await instagramClient.ExchangeCodeForTokenAsync(tokenRequest);
                
                // Get user info
                var userInfo = await instagramClient.GetUserInfoAsync(tokenResponse.AccessToken);

                // Process Instagram connection
                if (stateData == null)
                {
                    throw new BadRequestException("Invalid or expired state");
                }
                var result = await ProcessInstagramConnectionAsync(userInfo, tokenResponse, stateData.Value);
                
                // Mark connection as completed for one-time code exchange
                var connectionStatusKey = $"instagram:connection:{request.State}";
                await cache.SetStringAsync(connectionStatusKey, "completed", new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });
                
                return result;
            }
            finally
            {
                // Clean up state
                await cache.RemoveAsync($"{StateKeyPrefix}{request.State}");
            }
        }

        public async Task<InstagramConnectResult> ExchangeOneTimeCodeAsync(InstagramOneTimeCodeExchange exchange)
        {
            // Validate one-time code
            var hashedState = await cache.GetStringAsync($"{OneTimeCodeKeyPrefix}{exchange.OneTimeCode}");
            
            if (string.IsNullOrEmpty(hashedState) || hashedState != exchange.State)
            {
                throw new BadRequestException("Invalid or expired one-time code");
            }

            // Get state data
            var stateData = await ValidateStateAsync(hashedState);
            if (stateData == null)
            {
                throw new BadRequestException("Invalid or expired state");
            }

            // Check if callback is completed
            var connectionStatusKey = $"instagram:connection:{hashedState}";
            var connectionStatus = await cache.GetStringAsync(connectionStatusKey);

            if (string.IsNullOrEmpty(connectionStatus))
            {
                // Connection not completed yet, return pending status
                return new InstagramConnectResult(
                    Connected: false,
                    InstagramId: "",
                    InstagramUsername: "",
                    AccountType: "",
                    GrantedPermissions: [],
                    TokenStatus: "pending"
                );
            }

            // Clean up one-time code and connection status
            await cache.RemoveAsync($"{OneTimeCodeKeyPrefix}{exchange.OneTimeCode}");
            await cache.RemoveAsync(connectionStatusKey);

            // Get current Instagram status
            var userId = stateData.Value.GetProperty("UserId").GetString() ?? "";
            var seller = await dbContext.Sellers
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (seller == null || !seller.InstagramConnected)
            {
                throw new BadRequestException("Instagram connection failed");
            }

            return new InstagramConnectResult(
                Connected: seller.InstagramConnected,
                InstagramId: seller.InstagramId!,
                InstagramUsername: seller.InstagramUsername!,
                AccountType: seller.InstagramAccountType!,
                GrantedPermissions: System.Text.Json.JsonSerializer.Deserialize<string[]>(seller.InstagramPermissions ?? "[]") ?? [],
                FacebookPageId: seller.FacebookPageId,
                TokenStatus: seller.TokenStatus ?? "unknown"
            );
        }

        public async Task<bool> DisconnectInstagramAsync(string userId)
        {
            var seller = await dbContext.Sellers
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (seller != null)
            {
                seller.InstagramId = null;
                seller.InstagramUsername = null;
                seller.InstagramConnected = false;
                seller.InstagramAccountType = null;
                seller.FacebookPageId = null;
                seller.PageAccessTokenEncrypted = null;
                seller.TokenExpiresAt = null;
                seller.TokenStatus = "disconnected";
                seller.InstagramPermissions = null;
                seller.UpdatedAt = DateTime.UtcNow;
                
                await dbContext.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<InstagramConnectResult?> GetInstagramStatusAsync(string userId)
        {
            var seller = await dbContext.Sellers
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (seller == null || !seller.InstagramConnected)
            {
                return null;
            }

            return new InstagramConnectResult(
                Connected: seller.InstagramConnected,
                InstagramId: seller.InstagramId!,
                InstagramUsername: seller.InstagramUsername!,
                AccountType: seller.InstagramAccountType!,
                GrantedPermissions: System.Text.Json.JsonSerializer.Deserialize<string[]>(seller.InstagramPermissions ?? "[]") ?? [],
                FacebookPageId: seller.FacebookPageId,
                TokenStatus: seller.TokenStatus ?? "unknown"
            );
        }

        private async Task<System.Text.Json.JsonElement?> ValidateStateAsync(string state)
        {
            var stateJson = await cache.GetStringAsync($"{StateKeyPrefix}{state}");
            
            if (string.IsNullOrEmpty(stateJson))
            {
                return null;
            }

            var stateData = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(stateJson);
            
            if (stateData.ValueKind == System.Text.Json.JsonValueKind.Null)
            {
                return null;
            }

            // Check if state is expired (10 minutes)
            var timestamp = DateTime.Parse(stateData.GetProperty("Timestamp").GetString() ?? "");
            if (DateTime.UtcNow - timestamp > TimeSpan.FromMinutes(StateTtlMinutes))
            {
                await cache.RemoveAsync($"{StateKeyPrefix}{state}");
                return null;
            }

            return stateData;
        }

        private async Task<InstagramConnectResult> ProcessInstagramConnectionAsync(InstagramBusinessUserInfo userInfo, InstagramTokenResponse tokenResponse, System.Text.Json.JsonElement stateData)
        {
            var userId = stateData.GetProperty("UserId").GetString() ?? "";
            var requiredPermissions = stateData.GetProperty("RequiredPermissions").EnumerateArray()
                .Select(x => x.GetString()).ToArray() ?? [];

            // Check for duplicate Instagram ID
            var existingSeller = await dbContext.Sellers
                .FirstOrDefaultAsync(s => s.InstagramId == userInfo.Id && s.UserId != userId);

            if (existingSeller != null)
            {
                throw new BadRequestException("This Instagram account is already connected to another seller");
            }

            // Validate required permissions
            var missingPermissions = requiredPermissions.Except(userInfo.GrantedPermissions ?? []).ToArray();
            if (missingPermissions.Length > 0)
            {
                throw new BadRequestException($"Missing required permissions: {string.Join(", ", missingPermissions)}");
            }

            // Get Facebook Pages and Instagram Business Accounts
            var pages = await instagramBusinessService.GetPagesAsync(tokenResponse.AccessToken);
            
            if (pages.Length == 0)
            {
                throw new BadRequestException("No Facebook Pages with Instagram Business accounts found. Please connect an Instagram Business account to a Facebook Page.");
            }

            // For now, use the first page (in future, allow user to select)
            var selectedPage = pages[0];
            var pageAccessToken = await instagramBusinessService.GetPageAccessTokenAsync(tokenResponse.AccessToken, selectedPage.Id);
            var connectedAccount = await instagramBusinessService.GetConnectedInstagramAccountAsync(pageAccessToken.AccessToken);

            // Get or create seller
            var seller = await dbContext.Sellers
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (seller == null)
            {
                // Create new seller record
                seller = new Seller
                {
                    UserId = userId,
                    PlanTier = "starter",
                    SettingsJson = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        notifications = true,
                        autoReply = false,
                        businessHours = new { start = "09:00", end = "18:00" }
                    })
                };
                dbContext.Sellers.Add(seller);
            }

            // Update seller with Instagram Business info
            seller.InstagramId = connectedAccount.InstagramBusinessAccountId; // This is the Instagram Business Account ID for DM messaging
            seller.InstagramUsername = connectedAccount.InstagramUsername;
            seller.InstagramConnected = true;
            seller.InstagramAccountType = userInfo.AccountType;
            seller.FacebookPageId = connectedAccount.PageId;
            seller.InstagramPermissions = System.Text.Json.JsonSerializer.Serialize(userInfo.GrantedPermissions);
            seller.TokenExpiresAt = DateTime.UtcNow.AddSeconds(pageAccessToken.ExpiresIn);
            seller.TokenStatus = "active";
            seller.UpdatedAt = DateTime.UtcNow;

            // Encrypt and store page access token
            seller.PageAccessTokenEncrypted = tokenEncryption.EncryptToken(pageAccessToken.AccessToken);

            await dbContext.SaveChangesAsync();

            return new InstagramConnectResult(
                Connected: true,
                InstagramId: connectedAccount.InstagramBusinessAccountId,
                InstagramUsername: connectedAccount.InstagramUsername,
                AccountType: userInfo.AccountType,
                GrantedPermissions: userInfo.GrantedPermissions ?? [],
                FacebookPageId: connectedAccount.PageId,
                TokenStatus: "active"
            );
        }

        private string GenerateSecureState()
        {
            var randomBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }
}
