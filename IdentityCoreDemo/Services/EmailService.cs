using System.Net;
using System.Net.Mail;
namespace IdentityCoreDemo.Services
{
    public class EmailService:IEmailService
    {
        public async Task<bool> SendMailAsync(string email, string subject, string message)
        {
            try
            {
                MailMessage mailMessage = new MailMessage();
                SmtpClient smtpClient = new SmtpClient();

                mailMessage.From = new MailAddress("mauryamandeep41@gmail.com");
                mailMessage.Subject = subject;
                mailMessage.To.Add(email);
                mailMessage.Body = message;
                mailMessage.IsBodyHtml = true;

                smtpClient.Port = 587;
                smtpClient.Host = "smtp.gmail.com";
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential("mauryamandeep41@gmail.com", "ktgw oggr rgap armx");
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtpClient.Send(mailMessage);
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
        }


    }
}
