using TransportionWebApi.Core.Constants;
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
            var errors = new List<LocalizedValidationError>();

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ValidationException(
                    ApiMessageKeys.FieldRequired, ApiFieldKeys.Password);
            }

            if (password.Length < MinimumPasswordLength)
            {
                errors.Add(
                    new LocalizedValidationError(ApiMessageKeys.PasswordMinimumLength, MinimumPasswordLength));
            }

            if (Encoding.UTF8.GetByteCount(password)
                > MaximumPasswordBytes)
            {
                errors.Add(
                    new LocalizedValidationError(ApiMessageKeys.PasswordMaximumBytes, MaximumPasswordBytes));
            }

            if (password.Contains('\0'))
            {
                errors.Add(
                    ApiMessageKeys.PasswordInvalidCharacter);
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