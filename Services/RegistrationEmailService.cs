using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using UserEmailRegistration.Models;

namespace UserEmailRegistration.Services
{
    public class RegistrationEmailService : IRegistrationEmailService
    {
        private readonly ILogger<RegistrationEmailService> _logger;
        private readonly RegistrationEmailSettings _settings;
        private readonly IWebHostEnvironment _environment;

        public RegistrationEmailService(
            IOptions<RegistrationEmailSettings> settings,
            ILogger<RegistrationEmailService> logger,
            IWebHostEnvironment environment)
        {
            _logger = logger;
            _settings = settings.Value;
            _environment = environment;
        }

        public async Task SendRegistrationEmailAsync(UserRegistrationViewModel model)
        {
            using var message = new MailMessage
            {
                Subject = "Your user registration details",
                Body = BuildBody(model),
                IsBodyHtml = false
            };

            message.To.Add(model.Email);
            message.From = new MailAddress(_settings.SenderEmail, _settings.SenderDisplayName);

            using var client = CreateClient();
            await client.SendMailAsync(message);

            _logger.LogInformation(
                "Registration email generated for form email {FormEmail} and delivered to {RecipientEmail}.",
                model.Email,
                model.Email);
        }

        public async Task SendRegistrationEmailWithTemplateAsync(UserRegistrationViewModel model)
        {
            var templatePath = Path.Combine(_environment.WebRootPath, "templates", "RegistrationTemplate.html");

            if (!File.Exists(templatePath))
            {
                throw new FileNotFoundException("Registration email template not found.", templatePath);
            }

            var templateBody = await File.ReadAllTextAsync(templatePath);

            // Replace placeholders dynamically
            var userName = $"{model.FirstName} {model.LastName}";
            templateBody = templateBody
                .Replace("{UserName}", userName)
                .Replace("{FirstName}", model.FirstName)
                .Replace("{LastName}", model.LastName)
                .Replace("{Email}", model.Email)
                .Replace("{TemporaryPassword}", model.TemporaryPassword)
                .Replace("{ActivationLink}", _settings.LoginUrl);

            using var message = new MailMessage
            {
                Subject = "Your user registration details",
                Body = templateBody,
                IsBodyHtml = true
            };

            message.To.Add(model.Email);
            message.From = new MailAddress(_settings.SenderEmail, _settings.SenderDisplayName);

            using var client = CreateClient();
            await client.SendMailAsync(message);

            _logger.LogInformation(
                "Template registration email generated for {FormEmail} and delivered to {RecipientEmail}.",
                model.Email,
                model.Email);
        }

        private SmtpClient CreateClient()
        {
            var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                EnableSsl = _settings.EnableSsl
            };

            if (!string.IsNullOrWhiteSpace(_settings.SmtpUsername))
            {
                client.Credentials = new NetworkCredential(_settings.SmtpUsername, _settings.SmtpPassword);
            }

            return client;
        }

        private string BuildBody(UserRegistrationViewModel model) =>
            $"""
            Hello {model.FirstName} {model.LastName},

            Your account has been registered successfully.

            First Name: {model.FirstName}
            Last Name: {model.LastName}
            Email: {model.Email}
            Temporary Password: {model.TemporaryPassword}
            Login Link: {_settings.LoginUrl}
            """;
    }
}
