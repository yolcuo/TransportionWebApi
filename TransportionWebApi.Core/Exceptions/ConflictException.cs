namespace TransportionWebApi.Core.Exceptions
{
    public class ConflictException : Exception
    {
        public string? RelatedEntityKey { get; }

        public ConflictException(string messageKey, string relatedEntityKey)
            : this(messageKey)
        {
            RelatedEntityKey = relatedEntityKey;
        }

        public ConflictException(string message)
            : base(message)
        {
        }
    }
}