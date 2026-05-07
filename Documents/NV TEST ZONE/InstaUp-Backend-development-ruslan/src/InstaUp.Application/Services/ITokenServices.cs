


namespace InstaUp.Application.Services
{
    public interface ITokenServices
    {
        Token CreateAccessToken(int second, AppUser appUser);
        string DecryptRefreshToken(string encryptedToken);
        string GenerateRefreshToken();
    }
}
