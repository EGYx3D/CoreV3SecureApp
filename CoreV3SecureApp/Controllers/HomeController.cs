using Microsoft.AspNetCore.Mvc;

namespace CoreV3SecureApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
