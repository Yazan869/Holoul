// Services/SmtpEmailSender.cs
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Holoul.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly string _host;
        private readonly int _port;
        private readonly string _username;
        private readonly string _password;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _host = _configuration["Smtp:Host"];
            _port = int.Parse(_configuration["Smtp:Port"] ?? "587"); // Use 587 as default
            _username = _configuration["Smtp:Username"];
            _password = _configuration["Smtp:Password"];

            if (string.IsNullOrEmpty(_host) || string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(_password))
            {
                _logger.LogWarning("SMTP settings are not fully configured in appsettings.json. Email sending might fail.");
            }
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            if (string.IsNullOrEmpty(_host) || string.IsNullOrEmpty(_username) || string.IsNullOrEmpty(_password))
            {
                _logger.LogError("Cannot send email. SMTP settings are missing or incomplete. Check your appsettings.json.");
                return; // Don't attempt to send if settings are missing
            }

            using (var client = new SmtpClient(_host, _port))
            {
                client.EnableSsl = true; // Use TLS/SSL
                client.Credentials = new NetworkCredential(_username, _password);

                var message = new MailMessage
                {
                    From = new MailAddress(_username),  // Or your configured "from" address
                    To = { new MailAddress(email) },
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                try
                {
                    await client.SendMailAsync(message);
                    _logger.LogInformation($"Email sent successfully to {email} with subject '{subject}'.");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"SMTP Email Sending Failed to {email}: {ex.Message}");
                    throw; // Re-throw the exception to be handled upstream
                }
            }
        }
    }
}