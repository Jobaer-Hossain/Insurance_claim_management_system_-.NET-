using System.Net;
using System.Net.Mail;
using System.Configuration;

namespace BLL.Utilities
{
    public static class EmailHelper
    {
        public static void SendEmail(string toEmail, string subject, string body)
        {
            var settings = new EmailSettings
            {
                Host = ConfigurationManager.AppSettings["Email.Host"],
                Port = int.Parse(ConfigurationManager.AppSettings["Email.Port"]),
                EnableSSL = bool.Parse(ConfigurationManager.AppSettings["Email.EnableSSL"]),
                UserName = ConfigurationManager.AppSettings["Email.UserName"],
                Password = ConfigurationManager.AppSettings["Email.Password"],
                FromEmail = ConfigurationManager.AppSettings["Email.FromEmail"]
            };

            var smtpClient = new SmtpClient(settings.Host, settings.Port)
            {
                Credentials = new NetworkCredential(settings.UserName, settings.Password),
                EnableSsl = settings.EnableSSL
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(settings.FromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);
            smtpClient.Send(mailMessage);
        }
    }
}
