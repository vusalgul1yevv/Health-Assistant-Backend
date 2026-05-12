using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace InstaUp.Infrastructure.Services
{
    public sealed class MailService : IMailService
    {
        public async Task SendMailAsync(string to, string subject, string body, bool isBodyHtml = true)
        => await SendMailAsync(new[] { to }, subject, body, isBodyHtml);

        public async Task SendMailAsync(string[] tos, string subject, string body, bool isBodyHtml = true)
        {
            MailMessage mail = new();
            mail.IsBodyHtml = isBodyHtml;


            foreach (var to in tos)
                mail.To.Add(to);


            mail.Subject = subject;
            mail.Body = body;


            mail.From = new MailAddress(Configuration.SmtpUser, "InstaUp", Encoding.UTF8);


            using (SmtpClient smtp = new())
            {
                smtp.Credentials = new NetworkCredential(Configuration.SmtpUser,Configuration.SmtpPassword );
                smtp.Port = Configuration.SmtpPort;
                smtp.EnableSsl = true;
                smtp.Host = Configuration.SmtpHost;


                await smtp.SendMailAsync(mail);
            }
        }
    }
}
