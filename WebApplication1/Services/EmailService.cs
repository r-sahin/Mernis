
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using WebApplication1.OptionsModel;

namespace WebApplication1.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }
        public async Task SendResetPasswordEmail(string resetEmailLink, string toEmail)
        {
            var smtpClient = new SmtpClient();
            smtpClient.Host=_settings.Host;
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Port = 587;
            smtpClient.Credentials=new NetworkCredential(_settings.Email, _settings.Password);
            smtpClient.EnableSsl = true;

            var message = new MailMessage();
            message.From=new MailAddress(_settings.Email);
            message.To.Add(toEmail);
            message.Subject = "Şifre Sıfırlama Linki";
            message.Body = @$"<h4> Şifrenizi yenilemek için aşağıdaki linke tıklayınız.
                                </h4>
                                <p>
                                  <a href='{resetEmailLink}'>Şifre Yenileme Linki</a>
                                </p>";
            message.IsBodyHtml = true;
            await smtpClient.SendMailAsync(message);
        }
    }
}
