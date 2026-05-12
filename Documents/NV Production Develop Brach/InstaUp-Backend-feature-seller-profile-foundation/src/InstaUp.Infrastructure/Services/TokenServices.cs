using System.Security.Cryptography;
using InstaUp.Contracts.Dto.Authorize;

namespace InstaUp.Infrastructure.Services
{
    public sealed class TokenServices(IConfiguration configuration) : ITokenServices
    {
        public Token CreateAccessToken(int second, AppUser appUser, IList<string> roles)
        {
            var token = new Token();

            var secret = configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is missing");
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            SigningCredentials credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            token.Expiration = DateTime.UtcNow.AddSeconds(second);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, appUser.Id),
                new Claim(ClaimTypes.Name, appUser.UserName!),
                new Claim(ClaimTypes.Email, appUser.Email!)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var securityToken = new JwtSecurityToken(
                audience: configuration["Jwt:Audience"],
                issuer: configuration["Jwt:Issuer"],
                expires: token.Expiration,
                notBefore: DateTime.UtcNow,
                signingCredentials: credentials,
                claims: claims
            );

            JwtSecurityTokenHandler tokenHandler = new();
            token.AccessToken = tokenHandler.WriteToken(securityToken);
            token.User = new UserResponseDto
            {
                Id = appUser.Id,
                Email = appUser.Email!,
                Role = string.Join(",", roles)
            };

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
