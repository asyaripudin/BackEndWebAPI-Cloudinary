using System.Security.Cryptography;
using System.Text;
namespace WebApi.Services
{
    public class EncryptionService
    {
        private readonly string key = "12345678901234567890123456789012";
        // harus 32 karakter untuk AES-256

        //coding enkrip
        public string Encrypt(string plainText)
        {
            using var aes = Aes.Create();

            aes.Key = Encoding.UTF8.GetBytes(key);
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();

            byte[] textBytes = Encoding.UTF8.GetBytes(plainText);

            byte[] encryptedBytes =
                encryptor.TransformFinalBlock(
                    textBytes,
                    0,
                    textBytes.Length
                );


            // gabungkan IV + encrypted data
            byte[] result =
                aes.IV.Concat(encryptedBytes).ToArray();


            return Convert.ToBase64String(result)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }

        //coding dekrip
        public string Decrypt(string cipherText)
        {
            cipherText = cipherText
                .Replace("-", "+")
                .Replace("_", "/");

            while (cipherText.Length % 4 != 0)
            {
                cipherText += "=";
            }


            byte[] fullCipher =
                Convert.FromBase64String(cipherText);


            using var aes = Aes.Create();


            aes.Key = Encoding.UTF8.GetBytes(key);


            byte[] iv = fullCipher.Take(16).ToArray();

            byte[] cipher =
                fullCipher.Skip(16).ToArray();


            aes.IV = iv;


            using var decryptor =
                aes.CreateDecryptor();


            byte[] decryptedBytes =
                decryptor.TransformFinalBlock(
                    cipher,
                    0,
                    cipher.Length
                );


            return Encoding.UTF8.GetString(
                decryptedBytes
            );
        }
    }
}
