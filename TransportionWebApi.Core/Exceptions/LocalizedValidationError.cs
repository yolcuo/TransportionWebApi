namespace TransportionWebApi.Core.Exceptions
{
    public sealed record LocalizedValidationError(
        string Key, params object[] Arguments)
    {
        public static implicit operator LocalizedValidationError(string key)
            => new(key);
    }
}
