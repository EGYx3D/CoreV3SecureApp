using CoreV3SecureApp.Models;
using CoreV3SecureApp.Services;
using CoreV3SecureApp.Services.Password;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoreV3SecureApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IPasswordStrategy _passwordStrategy;
        private readonly EmailSender _emailSender;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IPasswordStrategy passwordStrategy, EmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _passwordStrategy = passwordStrategy;
            _emailSender = emailSender;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string email, string fullName)
        {
            var user = new ApplicationUser { UserName = email, Email = email, FullName = fullName };

            var generatedPassword = _passwordStrategy.GeneratePassword();
            var result = await _userManager.CreateAsync(user, generatedPassword);

            if (result.Succeeded)
            {
                var emailSent = await SendEmail(email, generatedPassword);

                if(emailSent != null)
                {
                    return RedirectToAction("Login");
                }
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View();
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string input, string password)
        {
            var user = await _userManager.FindByNameAsync(input) ?? await _userManager.FindByEmailAsync(input);
            if (user != null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, password, false, false);
                if (result.Succeeded) return RedirectToAction("Index", "Profile");
            }
            ModelState.AddModelError("", "Invalid login attempt.");
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> SendEmail(string toEmail, string password)
        {
            try
            {
                var body =
                    $"Hello,{Environment.NewLine}{Environment.NewLine}" +
                    "Here is your password to log into our site." + Environment.NewLine +
                    "If you haven't tried registering with us, please disregard this email." + Environment.NewLine +
                    $"Password: {password}{Environment.NewLine}{Environment.NewLine}" +
                    "Thanks," + Environment.NewLine +
                    "Core V3 Secure App";

                await _emailSender.SendEmailAsync(
                    toEmail,
                    "Core V3 Secure App Registration",
                    body
                );

                return Ok("Email sent, thanks for registering!");

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Failed to send email.\n" + ex.Message);
                return null;
            }
        }
    }
}
