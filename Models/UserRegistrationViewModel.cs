using System.ComponentModel.DataAnnotations;

namespace UserEmailRegistration.Models
{
    public class UserRegistrationViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Temporary Password")]
        [DataType(DataType.Password)]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z\d]).{10,}$",
            ErrorMessage = "Temporary Password must be at least 10 characters and include uppercase, lowercase, numeric, and special characters.")]
        public string TemporaryPassword { get; set; } = string.Empty;
    }
}
