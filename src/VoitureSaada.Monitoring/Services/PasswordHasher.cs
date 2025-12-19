using System.Security.Cryptography;
using System.Text;

namespace VoitureSaada.Monitoring.Services
{
    /// <summary>
    /// Service for hashing and verifying passwords using PBKDF2 with SHA256
    /// </summary>
    public class PasswordHasher
    {
        private const int SaltSize = 16; // 128 bits
        private const int HashSize = 32; // 256 bits
        private const int Iterations = 100000; // OWASP recommended minimum

        /// <summary>
        /// Hashes a password using PBKDF2
        /// </summary>
        public string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Verifies a password against a stored hash
        /// </summary>
        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            try
            {
                var parts = storedHash.Split('.');
                if (parts.Length != 2)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] storedHashBytes = Convert.FromBase64String(parts[1]);

                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );

                return CryptographicOperations.FixedTimeEquals(hash, storedHashBytes);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if a stored hash is in the old plaintext format
        /// </summary>
        public bool IsPlaintextPassword(string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
                return false;

            return !storedHash.Contains('.');
        }
    }
}
