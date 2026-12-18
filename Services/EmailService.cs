using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace EstateWebsite.Services
{
    // SMTP settings are read from configuration (section "EmailSettings").
    // Never commit real credentials: use "dotnet user-secrets" or environment variables.
    public class EmailService : IEmailSender
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var settings = _configuration.GetSection("EmailSettings");
            var from = settings["From"];
            var password = settings["Password"];
            var host = settings["Host"] ?? "smtp-mail.outlook.com";
            var port = int.TryParse(settings["Port"], out var p) ? p : 587;

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(password))
                return; // email sending is disabled until EmailSettings are configured

            using var message = new MailMessage
            {
                From = new MailAddress(from),
                Subject = subject,
                Body = $"<html><body>{htmlMessage}</body></html>",
                IsBodyHtml = true
            };
            message.To.Add(email);

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(from, password)
            };

            await client.SendMailAsync(message);
        }
    }
}
