namespace TransportionWebApi.BL.Models
{
    public class SessionValidationResult
    {
        public bool IsValid { get; set; }

        public bool MustChangePassword { get; set; }
    }
}