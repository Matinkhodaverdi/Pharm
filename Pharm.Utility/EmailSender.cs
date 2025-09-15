using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Pharm.Utility
{
    public class EmailSender : IEmailSender
    {
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var password = Environment.GetEnvironmentVariable("EMAIL_PASSWORD");
            var myMail = "matinkhodaverdi02@gmail.com";

            using (var mail = new MailMessage())
            using (var smtpServer = new SmtpClient("smtp.gmail.com", 587))
            {
                mail.From = new MailAddress(myMail, "ورود خروج");
                mail.To.Add(email);
                mail.Subject = subject;
                mail.Body = htmlMessage;
                mail.IsBodyHtml = true;

                smtpServer.Credentials = new NetworkCredential(myMail, password);
                smtpServer.EnableSsl = true;

                try
                {
                    await smtpServer.SendMailAsync(mail);
                }
                catch (Exception ex)
                {

                    Console.WriteLine($"خطایی رخ داده است: {ex.Message}");
                }
            }
        }
    }
}
