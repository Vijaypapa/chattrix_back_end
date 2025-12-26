using System.Text;
using System.Security.Cryptography;

namespace Chattrix.Domain.Common.Helper
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Converts a plain-text password into a SHA-256 hashed password.
        /// </summary>
        /// <param name="password">The plain-text password.</param>
        /// <returns>SHA-256 hashed password in hexadecimal format.</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                //throw new ArgumentException("Password cannot be null or empty", nameof(password));
                return password;

            try
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(password);
                    byte[] hashBytes = sha256.ComputeHash(bytes);

                    // Convert byte array to hexadecimal string
                    StringBuilder builder = new StringBuilder();
                    foreach (var b in hashBytes)
                    {
                        builder.Append(b.ToString("x2")); // Convert to lowercase hex
                    }

                    return builder.ToString();
                }
            }
            catch (Exception)
            {
                return password;
            }
        }

        public static string GenerateTemporaryPassword()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@#$%";
            var random = new Random();
            var tempPassword = new StringBuilder();
            for (int i = 0; i < 10; i++)
            {
                tempPassword.Append(chars[random.Next(chars.Length)]);
            }
            return tempPassword.ToString();
        }
    }
}
