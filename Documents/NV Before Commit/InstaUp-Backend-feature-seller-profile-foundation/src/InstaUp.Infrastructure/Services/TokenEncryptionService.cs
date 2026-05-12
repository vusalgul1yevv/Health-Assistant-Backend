using System.Security.Cryptography;
using System.Text;
using InstaUp.Infrastructure;

namespace InstaUp.Infrastructure.Services
{
    public interface ITokenEncryptionService
    {
        string EncryptToken(string token);
        string DecryptToken(string encryptedToken);
    }

    public class TokenEncryptionService : ITokenEncryptionService
    {
        private readonly byte[] _key;

        public TokenEncryptionService()
        {
            // Use separate token encryption key
            var keyString = Configuration.TokenEncryptionKey;
            _key = Encoding.UTF8.GetBytes(keyString);
            
            // Ensure key is exactly 32 bytes for AES-256
            if (_key.Length != 32)
            {
                // Hash the key to get 32 bytes
                using var sha256 = SHA256.Create();
                _key = sha256.ComputeHash(_key);
            }
        }

        public string EncryptToken(string token)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();
            using var msEncrypt = new MemoryStream();
            
            // Write IV at the beginning
            msEncrypt.Write(aes.IV, 0, aes.IV.Length);
            
            using var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
            using var swEncrypt = new StreamWriter(csEncrypt);
            swEncrypt.Write(token);
            
            swEncrypt.Close();
            csEncrypt.Close();
            
            return Convert.ToBase64String(msEncrypt.ToArray());
        }

        public string DecryptToken(string encryptedToken)
        {
            var fullCipher = Convert.FromBase64String(encryptedToken);

            using var aes = Aes.Create();
            aes.Key = _key;

            // Extract IV from the beginning of the encrypted data
            var iv = new byte[aes.BlockSize / 8];
            var cipher = new byte[fullCipher.Length - iv.Length];

            Array.Copy(fullCipher, 0, iv, 0, iv.Length);
            Array.Copy(fullCipher, iv.Length, cipher, 0, cipher.Length);

            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor();
            using var msDecrypt = new MemoryStream(cipher);
            using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt);
            
            return srDecrypt.ReadToEnd();
        }
    }
}
