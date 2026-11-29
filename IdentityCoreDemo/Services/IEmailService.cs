namespace IdentityCoreDemo.Services
{
    public interface IEmailService
    {
        Task<bool> SendMailAsync(string email, string subject, string message);
    }
}
