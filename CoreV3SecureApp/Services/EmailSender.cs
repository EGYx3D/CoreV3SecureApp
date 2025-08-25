using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace CoreV3SecureApp.Services
{
    public class EmailSender
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;
        private readonly bool _enableSsl;

        public EmailSender(string smtpHost, int smtpPort, string smtpUser, string smtpPass, bool enableSsl = true)
        {
            _smtpHost = smtpHost;
            _smtpPort = smtpPort;
            _smtpUser = smtpUser;
            _smtpPass = smtpPass;
            _enableSsl = enableSsl;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            using (var client = new SmtpClient(_smtpHost, _smtpPort))
            {
                client.Credentials = new NetworkCredential(_smtpUser, _smtpPass);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.EnableSsl = _enableSsl;
                client.UseDefaultCredentials = false;
                client.Timeout = 15000;

                var mail = new MailMessage
                {
                    From = new MailAddress(_smtpUser, "Reem Hassan"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mail.To.Add(toEmail);

                await client.SendMailAsync(mail);
            }
        }
    }
}