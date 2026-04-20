using UserEmailRegistration.Models;

namespace UserEmailRegistration.Services
{
    public interface IRegistrationEmailService
    {
        Task SendRegistrationEmailAsync(UserRegistrationViewModel model);
        Task SendRegistrationEmailWithTemplateAsync(UserRegistrationViewModel model);
    }
}
