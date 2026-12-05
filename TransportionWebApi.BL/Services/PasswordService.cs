using System.Text;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;

namespace TransportionWebApi.BL.Services
{
    public class PasswordService : IPasswordService
    {
        private const int WorkFactor = 12;

        private const int MinimumPasswordLength = 8;

        private const int MaximumPasswordBytes = 72;

        public void ValidatePassword(string password)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ValidationException(
                    "Password is required.");
            }

            if (password.Length < MinimumPasswordLength)
            {
                errors.Add(
                    $"Password must contain at least " +
                    $"{MinimumPasswordLength} characters.");
            }

            if (Encoding.UTF8.GetByteCount(password)
                > MaximumPasswordBytes)
            {
                errors.Add(
                    $"Password cannot exceed " +
                    $"{MaximumPasswordBytes} UTF-8 bytes.");
            }

            if (password.Contains('\0'))
            {
                errors.Add(
                    "Password contains an invalid character.");
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }
        }

        public string HashPassword(string password)
        {
            ValidatePassword(password);

            return BCrypt.Net.BCrypt.HashPassword(
                password,
                workFactor: WorkFactor);
        }

        public bool VerifyPassword(
            string password,
            string passwordHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrWhiteSpace(passwordHash))
            {
                return false;
            }

            if (Encoding.UTF8.GetByteCount(password)
                > MaximumPasswordBytes ||
                password.Contains('\0'))
            {
                return false;
            }

            try
            {
                return BCrypt.Net.BCrypt.Verify(
                    password,
                    passwordHash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        public bool NeedsRehash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                return true;
            }

            return BCrypt.Net.BCrypt.PasswordNeedsRehash(
                passwordHash,
                WorkFactor);
        }
    }
}