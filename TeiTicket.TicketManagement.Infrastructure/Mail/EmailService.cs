using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Models.Mail;

namespace TeiTicket.TicketManagement.Infrastructure.Mail
{
    public class EmailService : IEmaileService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> mailSettings)
        {
            _emailSettings = mailSettings.Value;
        }

        public async Task<bool> SendEmail(Email email)
        {
            try
            {
                using var client = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_emailSettings.FromAddress, _emailSettings.Password)
                };

                // Build HTML body
                string htmlBody = email.Body;
                string btnText = email.BtnText;

                if (!string.IsNullOrEmpty(email.Link))
                {
                    htmlBody += $@"
                <br/><br/>
                <a href='{email.Link}' style='
                    display: inline-block;
                    padding: 10px 20px;
                    font-size: 16px;
                    color: white;
                    background-color: #007bff;
                    text-decoration: none;
                    border-radius: 5px;
                '>{btnText}</a>
                <br/><br/>
                If the button doesn't work, copy and paste this link into your browser:<br/>
                {email.Link}
            ";
                }

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.FromAddress, _emailSettings.FromName),
                    Subject = email.Subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email.To);

                await client.SendMailAsync(mailMessage);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
