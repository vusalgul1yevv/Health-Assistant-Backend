


using InstaUp.Application.Validator;
using InstaUp.Contracts.Dto.Authorize;
using InstaUp.Domain.Entities.Identity;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace InstaUp.Infrastructure.Services
{
    public sealed class OtpService(Microsoft.AspNetCore.Identity.UserManager<AppUser> _userManager, IDistributedCache _cache) : IOtpService
    {
        private const string OtpKeyPrefix = "otp:code:";
        private const string CooldownKeyPrefix = "otp:cooldown:";
        private const string AttemptKeyPrefix = "otp:attempts:";
        private const int MaxAttempts = 5;

        public async Task<bool> EmailConfiremed(string userId)
        {
            AppUser? user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmResult = await _userManager.ConfirmEmailAsync(user, token);
            return confirmResult.Succeeded;
        }

        public string GenerateVerificationCode(int length = 6)
        {
            return SecurityHelper.GenerateSecureOTP(length);
        }

        public Task Remove(string id)
        {
            _cache.Remove($"{OtpKeyPrefix}{id}");
            _cache.Remove($"{AttemptKeyPrefix}{id}");
            return Task.CompletedTask;
        }

        public async Task SaveVerificationCodeAsync(string userId, string code)
        {
            // Check cooldown
            var cooldownKey = $"{CooldownKeyPrefix}{userId}";
            if (!string.IsNullOrEmpty(await _cache.GetStringAsync(cooldownKey)))
                throw new BadRequestException("Yeni kod üçün 60 saniyə gözləməlisiniz.");

            var cacheKey = $"{OtpKeyPrefix}{userId}";
            var hashedCode = SecurityHelper.HashCode(code);

            // Save OTP Hash (3-5 min TTL)
            var otpTtl = TimeSpan.FromMinutes(5);
            await _cache.SetStringAsync(cacheKey, hashedCode, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = otpTtl
            });

            // Set Cooldown (60 sec)
            await _cache.SetStringAsync(cooldownKey, "active", new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
            });

            // Reset attempts
            await _cache.RemoveAsync($"{AttemptKeyPrefix}{userId}");
        }

        public async Task VerificationCodeAsync(CreateVerifactionDto model)
        {
            var attemptKey = $"{AttemptKeyPrefix}{model.UserId}";
            var attemptStr = await _cache.GetStringAsync(attemptKey);
            int attempts = string.IsNullOrEmpty(attemptStr) ? 0 : int.Parse(attemptStr);

            if (attempts >= MaxAttempts)
                throw new BadRequestException("Həddindən artıq yanlış cəhd. Zəhmət olmasa yeni kod tələb edin.");

            var cacheKey = $"{OtpKeyPrefix}{model.UserId}";
            var hashedCode = await _cache.GetStringAsync(cacheKey);

            if (string.IsNullOrEmpty(hashedCode))
                throw new BadRequestException("Təsdiqləmə kodu mövcud deyil və ya vaxtı bitib.");

            if (SecurityHelper.HashCode(model.Code) != hashedCode)
            {
                attempts++;
                await _cache.SetStringAsync(attemptKey, attempts.ToString(), new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });
                throw new BadRequestException($"Daxil edilən təsdiqləmə kodu yanlışdır. Qalan cəhd: {MaxAttempts - attempts}");
            }

            var isConfirmed = await EmailConfiremed(model.UserId);
            if (isConfirmed)
            {
                await Remove(model.UserId);
            }
            else
            {
                throw new InternalServerException("Email təsdiqlənməsi zamanı xəta baş verdi.");
            }
        }
    }
}
