namespace TransportionWebApi.Core.Exceptions
{
    public class ValidationException : Exception
    {
        public List<string> Errors { get; }

        public ValidationException(string message)
            : base(message)
        {
            Errors = new List<string> { message };
        }

        public ValidationException(List<string> errors)
            : base("Validation failed.")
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