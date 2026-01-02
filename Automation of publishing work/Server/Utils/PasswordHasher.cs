using System.Security.Cryptography;

namespace Automation_of_publishing_work.Server.Utils
{
    public class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));

            byte[] salt = RandomNumberGenerator.GetBytes(16); 
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 10000, HashAlgorithmName.SHA256, 32);

            byte[] dst = new byte[1 + salt.Length + hash.Length];
            dst[0] = 0;
            Buffer.BlockCopy(salt, 0, dst, 1, salt.Length);
            Buffer.BlockCopy(hash, 0, dst, 1 + salt.Length, hash.Length);

            return Convert.ToBase64String(dst);
        }

        public static bool VerifyHashedPassword(string hashedPassword, string password)
        {
            if (hashedPassword == null) return false;
            if (password == null) throw new ArgumentNullException(nameof(password));

            byte[] src = Convert.FromBase64String(hashedPassword);
            if (src[0] != 0) return false;

            byte[] salt = new byte[16];
            Buffer.BlockCopy(src, 1, salt, 0, salt.Length);

            byte[] storedHash = new byte[32];
            Buffer.BlockCopy(src, 1 + salt.Length, storedHash, 0, storedHash.Length);

            byte[] computedHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 10000, HashAlgorithmName.SHA256, 32);

            return ByteArraysEqual(storedHash, computedHash);
        }

        private static bool ByteArraysEqual(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }
    }
}
