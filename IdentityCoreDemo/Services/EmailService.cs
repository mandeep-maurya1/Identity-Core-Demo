
using System.Net;
using System.Net.Mail;

namespace IdentityCoreDemo.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendMailAsync(
            string email,
            string subject,
            string message)
        {
            try
            {
                string senderEmail =
                    _configuration["EmailSettings:Email"]
                    ?? throw new InvalidOperationException("Sender email not configured.");

                string password =
                    _configuration["EmailSettings:AppPassword"]
                    ?? throw new InvalidOperationException("App password not configured.");

                using MailMessage mailMessage = new MailMessage();

                mailMessage.From = new MailAddress(senderEmail);
                mailMessage.To.Add(email);
                mailMessage.Subject = subject;
                mailMessage.Body = message;
                mailMessage.IsBodyHtml = true;

                using SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);

                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(
                    senderEmail,
                    password
                );

                await smtpClient.SendMailAsync(mailMessage);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
