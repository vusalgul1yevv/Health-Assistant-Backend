
using System.Security.Cryptography;

namespace InstaUp.Infrastructure;

public static class SecurityHelper
{
    // Bu metod istifadəçiyə unikal açar yaradacaq
    public static string GenerateUserSecretKey(string userId)
    {
        // İstifadəçi ID ilə açar yaradılır (uniqallığı təmin edir)
        using (var sha256 = SHA256.Create())
        {
            var userKeyBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(userId));
            return Convert.ToBase64String(userKeyBytes).Substring(0, 32); // Açarın uzunluğunu 32 simvolla məhdudlaşdırırıq
        }
    }

    // Verifikasiya kodunu hash-ləyən metod (Köhnə Encrypt əvəzinə)
    public static string HashCode(string code)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(code));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    // Kriptoqrafik təhlükəsiz OTP yaradan metod
    public static string GenerateSecureOTP(int length = 6)
    {
        const string chars = "0123456789";
        var otp = new char[length];
        using (var rng = RandomNumberGenerator.Create())
        {
            var bytes = new byte[length];
            rng.GetBytes(bytes);
            for (int i = 0; i < length; i++)
            {
                otp[i] = chars[bytes[i] % chars.Length];
            }
        }
        return new string(otp);
    }
}