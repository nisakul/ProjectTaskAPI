using System.Security.Cryptography;

namespace ProjectTaskAPI.Helpers
{
    public static class PasswordHelper
    {
        public static void CreatePasswordHash(
            string password,
            out string passwordHash,
            out string passwordSalt)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(32);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32);

            passwordSalt = Convert.ToBase64String(salt);
            passwordHash = Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(
            string password,
            string passwordHash,
            string passwordSalt)
        {
            byte[] salt = Convert.FromBase64String(passwordSalt);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32);

            return CryptographicOperations.FixedTimeEquals(
                hash,
                Convert.FromBase64String(passwordHash));
        }
    }
}