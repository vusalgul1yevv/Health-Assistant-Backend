


namespace InstaUp.Application.Services
{
    public interface ITokenServices
    {
        Token CreateAccessToken(int second, AppUser appUser, IList<string> roles);
        string DecryptRefreshToken(string encryptedToken);
        string GenerateRefreshToken();
    }
}
