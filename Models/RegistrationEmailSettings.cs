using System.ComponentModel.DataAnnotations;

namespace UserEmailRegistration.Models
{
    public class RegistrationEmailSettings : IValidatableObject
    {
        public const string SectionName = "RegistrationEmail";

        [Required]
        [EmailAddress]
        public string SenderEmail { get; set; } = "noreply@example.com";

        [Required]
        public string SenderDisplayName { get; set; } = "User Registration";

        [Required]
        public string LoginUrl { get; set; } = "https://localhost:5001/login";

        public string SmtpHost { get; set; } = string.Empty;

        [Range(1, 65535)]
        public int SmtpPort { get; set; } = 25;

        public bool EnableSsl { get; set; }

        [EmailAddress]
        public string? SmtpUsername { get; set; }

        public string? SmtpPassword { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(SmtpHost))
            {
                yield return new ValidationResult(
                    "SmtpHost is required.",
                    new[] { nameof(SmtpHost) });
            }

            var hasUsername = !string.IsNullOrWhiteSpace(SmtpUsername);
            var hasPassword = !string.IsNullOrWhiteSpace(SmtpPassword);

            if (hasUsername && !hasPassword)
            {
                yield return new ValidationResult(
                    "SmtpPassword is required when SmtpUsername is provided.",
                    new[] { nameof(SmtpPassword) });
            }

            if (!hasUsername && hasPassword)
            {
                yield return new ValidationResult(
                    "SmtpUsername is required when SmtpPassword is provided.",
                    new[] { nameof(SmtpUsername) });
            }
        }
    }
}
