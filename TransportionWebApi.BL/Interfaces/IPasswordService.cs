namespace TransportionWebApi.BL.Interfaces
{
    public interface IPasswordService
    {
        void ValidatePassword(string password);

        string HashPassword(string password);

        bool VerifyPassword(
            string password,
            string passwordHash);

        bool NeedsRehash(string passwordHash);
    }
}