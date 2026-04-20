using Microsoft.AspNetCore.Mvc;
using UserEmailRegistration.Models;
using UserEmailRegistration.Services;

namespace UserEmailRegistration.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IRegistrationEmailService _emailService;
        private readonly ILogger<RegistrationController> _logger;
        public RegistrationController(
            IRegistrationEmailService emailService,
            ILogger<RegistrationController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new UserRegistrationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserRegistrationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            try
            {
                await _emailService.SendRegistrationEmailAsync(model);
            }
            catch (OperationCanceledException)
            {
                ModelState.AddModelError(string.Empty, "The request was canceled before the email could be sent.");
                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send registration email for {Email}.", model.Email);
                ModelState.AddModelError(
                    string.Empty,
                    "We could not send the registration email right now. Please try again.");
                return View("Index", model);
            }

            TempData["StatusMessage"] = $"Registration email sent to {model.Email}.";

            _logger.LogInformation("Registration form submitted for {Email}. Email sent to {RecipientEmail}.", model.Email, model.Email);

            ModelState.Clear();
            return View("Index", new UserRegistrationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterViaTemplate(UserRegistrationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            try
            {
                await _emailService.SendRegistrationEmailWithTemplateAsync(model);
            }
            catch (FileNotFoundException ex)
            {
                _logger.LogError(ex, "Registration email template file not found.");
                ModelState.AddModelError(
                    string.Empty,
                    "Email template file is missing. Please contact the administrator.");
                return View("Index", model);
            }
            catch (OperationCanceledException)
            {
                ModelState.AddModelError(string.Empty, "The request was canceled before the email could be sent.");
                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send template registration email for {Email}.", model.Email);
                ModelState.AddModelError(
                    string.Empty,
                    "We could not send the registration email right now. Please try again.");
                return View("Index", model);
            }

            TempData["StatusMessage"] = $"Registration email (via template) sent to {model.Email}.";

            _logger.LogInformation("Registration via template submitted for {Email}. Email sent to {RecipientEmail}.", model.Email, model.Email);

            ModelState.Clear();
            return View("Index", new UserRegistrationViewModel());
        }
    }
}
