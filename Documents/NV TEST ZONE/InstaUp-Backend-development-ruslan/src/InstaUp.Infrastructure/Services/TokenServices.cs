using System.Security.Cryptography;
using InstaUp.Contracts.Dto.Authorize;

namespace InstaUp.Infrastructure.Services
{
    public sealed class TokenServices : ITokenServices
    {
        public Token CreateAccessToken(int second, AppUser appUser)
        {
            var token = new Token();

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.JwtSecret ));

            SigningCredentials credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            token.GetToken.ExpireAt = DateTime.UtcNow.ToLocalTime().AddSeconds(second);

            var securityToken = new JwtSecurityToken(
                audience: Configuration.JwtAudience,
                issuer: Configuration.JwtIssuer,
                expires: token.GetToken.ExpireAt,
                notBefore: DateTime.UtcNow,
                signingCredentials: credentials,
                claims: new List<Claim> { new Claim(ClaimTypes.Name, appUser.UserName) }

                );

            JwtSecurityTokenHandler tokenHandler = new();
            token.GetToken.AccessToken = tokenHandler.WriteToken(securityToken);

            return token;

        }
        public  string GenerateRefreshToken()
        {
            var randomBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }

        public string DecryptRefreshToken(string encryptedToken)
        {
            var key = Configuration.EncryptionKey;
            var keyBytes = Encoding.UTF8.GetBytes(key);

            if (keyBytes.Length != 32)
                throw new Exception("Key 32 simvol olmalıdır");

            var bytes = Convert.FromBase64String(encryptedToken);

            return Encoding.UTF8.GetString(bytes);
        }
    }
}
