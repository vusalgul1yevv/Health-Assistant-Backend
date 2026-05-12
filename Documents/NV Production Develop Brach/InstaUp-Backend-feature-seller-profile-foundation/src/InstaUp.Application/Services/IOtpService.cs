

namespace InstaUp.Application.Services
{
    public interface IOtpService
    {
        Task SaveVerificationCodeAsync(string userId, string code);
        Task VerificationCodeAsync(CreateVerifactionDto model);
        Task Remove(string id);

        Task<bool> EmailConfiremed(string userId);
        string GenerateVerificationCode(int length = 4);
    }
}
