


using InstaUp.Application.Validator;

namespace InstaUp.Infrastructure.Services
{
    public sealed class OtpService(Microsoft.AspNetCore.Identity.UserManager<AppUser> _userManager, IDistributedCache _cache) : IOtpService
    {
        public async Task<bool> EmailConfiremed(string userId)
        {
            AppUser? user = await _userManager.FindByIdAsync(userId);    
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var confirmResult = await _userManager.ConfirmEmailAsync(user, token);


            return true;

        }

        public string GenerateVerificationCode(int length = 6)
        {
            var random = new Random();
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public Task Remove(string id)
        {
            var cacheKey = $"VerificationCode_{id}";
            _cache.Remove(cacheKey);
            return Task.CompletedTask;
        }

        public async Task SaveVerificationCodeAsync(string userId, string code)
        {
            var cacheKey = $"VerificationCode_{userId}";
            var encryptedCode = SecurityHelper.EncryptVerificationCode(code, userId);

            var verificationCode = new VerifacationCode(userId, encryptedCode, DateTime.UtcNow.AddMinutes(60));

            var serializedData = JsonSerializer.Serialize(verificationCode);

            var cacheEntryOptions = new DistributedCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(60));

            await _cache.SetStringAsync(cacheKey, serializedData, cacheEntryOptions);
        }

        public async Task VerificationCodeAsync(CreateVerifactionDto model)
        {
            var cacheKey = $"VerificationCode_{model.UserId}";

            var cachedData = await _cache.GetStringAsync(cacheKey);
            if (string.IsNullOrEmpty(cachedData))
                throw new Exception("Təsdiqləmə kodu mövcud deyil və ya yanlışdır.");

            var cachedCode = JsonSerializer.Deserialize<VerifacationCode>(cachedData);
            if (cachedCode == null || cachedCode.Code != SecurityHelper.EncryptVerificationCode(model.Code, model.UserId))
                throw new BadRequestException("Daxil edilən təsdiqləmə kodu yanlışdır.");

            if (DateTime.UtcNow > cachedCode.ExpirationTime)
            {
                await Remove(model.UserId);
                throw new BadRequestException("Təsdiqləmə kodunun vaxtı bitib.");
            }

            var isConfirmed = await EmailConfiremed(cachedCode.UserId);
            if (isConfirmed) await Remove(cachedCode.UserId);
        }
    }
}
