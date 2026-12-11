namespace TransportionWebApi.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message)
            : base(message)
        {
        }
        public string? EntityNameKey { get; }

        public NotFoundException(
            string messageKey,
            string entityNameKey)
            : this(messageKey)
        {
            EntityNameKey = entityNameKey;
        }
    }
}