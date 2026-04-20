using Microsoft.AspNetCore.Mvc;

namespace UserEmailRegistration.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        [Route("login")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [Route("login")]
        public IActionResult Login(string email, string password)
        {
          
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both email and password.";
                return View();
            }

            // Simulate successful login
            return RedirectToAction("Index", "Registration");
        }
    }
}
