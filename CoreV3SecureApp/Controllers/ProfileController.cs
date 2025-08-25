using CoreV3SecureApp.Models;
using CoreV3SecureApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoreV3SecureApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly EmailSender _emailSender;

        public ProfileController(UserManager<ApplicationUser> userManager, EmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeName(string fullName)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                user.FullName = fullName;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var passChanged = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);

                if(passChanged.Succeeded)
                {
                    await SendEmail(user.Email, newPassword);
                }
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> SendEmail(string toEmail, string password)
        {
            try
            {
                var body =
                    $"Hello,{Environment.NewLine}{Environment.NewLine}" +
                    "Here is your updated password to log into our site." + Environment.NewLine +
                    "If you haven't reset your password, please inform us right away." + Environment.NewLine +
                    $"Password: {password}{Environment.NewLine}{Environment.NewLine}" +
                    "Thanks," + Environment.NewLine +
                    "Core V3 Secure App";

                await _emailSender.SendEmailAsync(
                    toEmail,
                    "Core V3 Secure App Password Change",
                    body
                );

                return Ok("Email sent.");

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Failed to send email.\n" + ex.Message);
                return null;
            }
        }
    }
}
