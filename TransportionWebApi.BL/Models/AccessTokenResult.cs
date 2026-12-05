namespace TransportionWebApi.BL.Models
{
    public class AccessTokenResult
    {
        public string Token { get; set; } = string.Empty;

        public DateTime ExpirationDate { get; set; }
    }
}