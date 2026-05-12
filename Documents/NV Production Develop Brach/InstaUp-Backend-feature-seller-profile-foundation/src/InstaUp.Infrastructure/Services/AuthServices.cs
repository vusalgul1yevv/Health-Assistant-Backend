

using InstaUp.Application.Validator;
using InstaUp.Contracts.Dto.Authorize;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using Google.Apis.Auth;
using InstaUp.Domain.Entities.Enum;
using InstaUp.Application.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using InstaUp.Domain.Entities.Identity;

namespace InstaUp.Infrastructure.Services
{
    public sealed class AuthServices(
        UserManager<AppUser> userManager,
        HttpClient _httpClient,
        IUserServices userServices,
        ITokenServices tokenServices,
        IOtpService otpService,
        ICurrentUserService currentUserService,
        IDistributedCache cache,
        SignInManager<AppUser> _signinManager) : IAuthServices
    {
        private const string ResetKeyPrefix = "auth:reset:";

        public async Task<Token> GoogleLogin(GoogleLoginDto model)
        {
            // Existing logic...
            var settings = new GoogleJsonWebSignature.ValidationSettings()
            {
                Audience = new List<string> { Configuration.GoogleClientId }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(model.IdToken, settings);

            var info = new UserLoginInfo("GOOGLE", payload.Subject, "GOOGLE");
            AppUser? user = await userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey)
          ?? throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır");

            var roles = await userManager.GetRolesAsync(user);
            var token = tokenServices.CreateAccessToken(900, user, roles);
            var refreshToken = tokenServices.GenerateRefreshToken();

            // Store hashed refresh token
            user.RefreshToken = SecurityHelper.HashCode(refreshToken);
            user.RefreshExpiredAt = DateTime.UtcNow.AddSeconds(900);
            await userManager.UpdateAsync(user);

            token.RefreshToken = refreshToken;
            return token;
        }

        public async Task<Token> LoginAsync(LoginDto loginDto)
        {
            AppUser user = await userManager.FindByEmailAsync(loginDto.Email)
                ?? throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır");

            if (!user.EmailConfirmed)
                throw new UnauthorizedAccessException("Email təsdiqlənməyib");

            var result = await _signinManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (!result.Succeeded)
                throw new UnauthorizedAccessException("Email və ya şifrə yanlışdır");

            var roles = await userManager.GetRolesAsync(user);

            // Remember Me logic
            int refreshTtlSeconds = loginDto.RememberMe ? 60 * 60 * 24 * 30 : 60 * 60 * 24; // 30 days vs 1 day
            
            var token = tokenServices.CreateAccessToken(900, user, roles);
            var refreshToken = tokenServices.GenerateRefreshToken();

            // Store hashed refresh token in DB
            user.RefreshToken = SecurityHelper.HashCode(refreshToken);
            user.RefreshExpiredAt = DateTime.UtcNow.AddSeconds(refreshTtlSeconds);
            await userManager.UpdateAsync(user);

            token.RefreshToken = refreshToken;
            token.Expiration = user.RefreshExpiredAt;

            return token;
        }

        public async Task<Token> RefreshTokenAsync(string model)
        {
            var hashedInputToken = SecurityHelper.HashCode(model);
            AppUser? user = userManager.Users.FirstOrDefault(u => u.RefreshToken == hashedInputToken);

            if (user != null && user.RefreshExpiredAt > DateTime.UtcNow)
            {
                var roles = await userManager.GetRolesAsync(user);
                
                // Refresh token rotation
                var token = tokenServices.CreateAccessToken(900, user, roles);
                var newRefreshToken = tokenServices.GenerateRefreshToken();

                user.RefreshToken = SecurityHelper.HashCode(newRefreshToken);
                // Keep the same expiry or extend it
                await userManager.UpdateAsync(user);

                token.RefreshToken = newRefreshToken;
                return token;
            }
            throw new UnauthorizedAccessException("Token yanlışdır və ya vaxtı bitib.");
        }

        public async Task ForgotPasswordAsync(ForgotPasswordDto model)
        {
            var user = await userManager.FindByEmailAsync(model.Email);
            // Generic response to prevent enumeration
            if (user == null) return;

            var code = otpService.GenerateVerificationCode();
            var hashedCode = SecurityHelper.HashCode(code);

            // Store in Redis (10 min TTL)
            var cacheKey = $"{ResetKeyPrefix}{model.Email}";
            await cache.SetStringAsync(cacheKey, hashedCode, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            });

            // IMailService call here (to be implemented)
            // await mailService.SendPasswordResetAsync(model.Email, code);
        }

        public async Task ResetPasswordAsync(ResetPasswordDto model)
        {
            if (model.NewPassword != model.ConfirmPassword)
                throw new BadRequestException("Şifrələr uyğun gəlmir.");

            var cacheKey = $"{ResetKeyPrefix}{model.Email}";
            var hashedCode = await cache.GetStringAsync(cacheKey);

            if (string.IsNullOrEmpty(hashedCode) || SecurityHelper.HashCode(model.Code) != hashedCode)
                throw new BadRequestException("Reset kodu yanlışdır və ya vaxtı bitib.");

            var user = await userManager.FindByEmailAsync(model.Email)
                ?? throw new BadRequestException("İstifadəçi tapılmadı.");

            var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
            var result = await userManager.ResetPasswordAsync(user, resetToken, model.NewPassword);

            if (!result.Succeeded)
                throw new BadRequestException(string.Join(", ", result.Errors.Select(e => e.Description)));

            // Invalidate refresh tokens
            user.RefreshToken = null;
            user.RefreshExpiredAt = DateTime.MinValue;
            await userManager.UpdateAsync(user);

            await cache.RemoveAsync(cacheKey);
        }

        public async Task LogoutAsync()
        {
            var userId = currentUserService.UserId;
            if (string.IsNullOrEmpty(userId)) return;

            var user = await userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.RefreshToken = null;
                user.RefreshExpiredAt = DateTime.MinValue;
                await userManager.UpdateAsync(user);
            }
        }

        public async Task<bool> RegisterAsync(RegisterDto model)
        {
            if (!model.TermsAccepted)
                throw new BadRequestException("İstifadəçi şərtləri qəbul edilməlidir.");

            if (model.Password != model.ConfirmPassword)
                throw new BadRequestException("Şifrələr uyğun gəlmir.");

            AppUser user = new()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.Code + model.PhoneNumber,
                BrithDate = model.BrithDate
            };

            var result = await userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                throw new Exception(string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));

            var code = otpService.GenerateVerificationCode();
            await otpService.SaveVerificationCodeAsync(user.Id, code);
            
            await userManager.AddToRoleAsync(user, nameof(RoleModel.Seller));
            
            return true;
        }
    }
}