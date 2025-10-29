namespace WebApplication1.Services
{
    public interface IMernisService
    {
        Task<bool> VerifyIdentityAsync(string tcNo, string firstName, string lastName, int birthYear);
    }
}
