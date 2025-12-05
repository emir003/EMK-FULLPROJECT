using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;


namespace CompetencySystem.Services
{
    public class PasswordService
    {
        // Hash пароль с использованием PBKDF2
        //public static string HashPassword(string password)
        //{
        //    byte[] salt = RandomNumberGenerator.GetBytes(16);
        //    byte[] subkey = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 100000, 32);
        //    var outputBytes = new byte[1 + 16 + 32];
        //    outputBytes[0] = 0x01; // version
        //    Buffer.BlockCopy(salt, 0, outputBytes, 1, 16);
        //    Buffer.BlockCopy(subkey, 0, outputBytes, 1 + 16, 32);
        //    return Convert.ToBase64String(outputBytes);
        //}


        //public static bool VerifyHashedPassword(string hashedPassword, string providedPassword)
        //{
        //    var decoded = Convert.FromBase64String(hashedPassword);
        //    if (decoded[0] != 0x01) return false;
        //    byte[] salt = new byte[16];
        //    Buffer.BlockCopy(decoded, 1, salt, 0, 16);
        //    byte[] storedSubkey = new byte[32];
        //    Buffer.BlockCopy(decoded, 17, storedSubkey, 0, 32);
        //    byte[] generatedSubkey = KeyDerivation.Pbkdf2(providedPassword, salt, KeyDerivationPrf.HMACSHA256, 100000, 32);
        //    return CryptographicOperations.FixedTimeEquals(storedSubkey, generatedSubkey);
        //}


        // Для разработки — просто возвращаем пароль
        public static string HashPassword(string password)
        {
            return password;
        }

        // Для разработки — просто сравниваем строки
        public static bool VerifyHashedPassword(string hashedPassword, string providedPassword)
        {
            return hashedPassword == providedPassword;
        }
    }
}
