using TransportionWebApi.Core.Constants;

namespace TransportionWebApi.Core.Exceptions
{
    public class ValidationException : Exception
    {
        public List<string> Errors { get; }
        public IReadOnlyList<LocalizedValidationError>? LocalizedErrors { get; }

        public ValidationException(List<LocalizedValidationError> errors)
            : this(errors.Select(x => x.Key).ToList())
        {
            LocalizedErrors = errors;
        }

        public ValidationException(string message)
            : base(message)
        {
            Errors = new List<string> { message };
        }

        public ValidationException(List<string> errors)
            : base(ApiMessageKeys.ValidationFailed)
        {
            Errors = errors;
        }
        public string? FieldNameKey { get; }

        public ValidationException(
            string messageKey,
            string fieldNameKey)
            : this(messageKey)
        {
            FieldNameKey = fieldNameKey;
        }
    }
}