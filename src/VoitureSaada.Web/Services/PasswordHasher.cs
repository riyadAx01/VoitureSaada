using System.Security.Cryptography;
using System.Text;

namespace VoitureSaada.Web.Services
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
        /// <param name="password">Plain text password</param>
        /// <returns>Base64 encoded hash with salt (format: salt.hash)</returns>
        public string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));

            // Generate a random salt
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // Hash the password
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            // Combine salt and hash: salt.hash
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Verifies a password against a stored hash
        /// </summary>
        /// <param name="password">Plain text password to verify</param>
        /// <param name="storedHash">Stored hash (format: salt.hash)</param>
        /// <returns>True if password matches, false otherwise</returns>
        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            if (string.IsNullOrEmpty(storedHash))
                return false;

            try
            {
                // Split the stored hash into salt and hash
                var parts = storedHash.Split('.');
                if (parts.Length != 2)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] storedHashBytes = Convert.FromBase64String(parts[1]);

                // Hash the input password with the same salt
                byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );

                // Compare the hashes using constant-time comparison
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
        /// <param name="storedHash">The stored password/hash</param>
        /// <returns>True if it's plaintext (no dot separator), false if it's a proper hash</returns>
        public bool IsPlaintextPassword(string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
                return false;

            // If it doesn't contain a dot, it's likely plaintext
            return !storedHash.Contains('.');
        }
    }
}
