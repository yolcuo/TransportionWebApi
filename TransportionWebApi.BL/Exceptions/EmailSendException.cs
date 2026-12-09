namespace TransportionWebApi.BL.Exceptions
{
    public class EmailSendException : Exception
    {
        public bool IsOutcomeUnknown { get; }

        public EmailSendException(
            string message,
            bool isOutcomeUnknown = false,
            Exception? innerException = null)
            : base(message, innerException)
        {
            IsOutcomeUnknown = isOutcomeUnknown;
        }
    }
}