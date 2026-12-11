namespace TransportionWebApi.Core.Responses
{
    public interface ILocalizableApiResponse
    {
        void LocalizeMessage(Func<string, string> translate);
    }
}