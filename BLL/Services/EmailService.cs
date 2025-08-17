using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class EmailService
    {
        public static async Task SendApprovalEmailAsync(string toEmail, string claimNumber, decimal? approvedAmount)
        {
            var message = new MailMessage("admin@insuranceapp.com", toEmail)
            {
                Subject = "Claim Approved",
                Body = $"Your claim #{claimNumber} has been approved. Approved Amount: {approvedAmount:C}."
            };

            using (var smtp = new SmtpClient("smtp.insuranceapp.com"))
            {
                smtp.Credentials = new NetworkCredential("admin@insuranceapp.com", "");
                smtp.EnableSsl = true;
                await smtp.SendMailAsync(message);
            }
        }
    }
}
