using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public HomeController(ILogger<HomeController> logger) => _logger = logger;

        public IActionResult Index()
        {
            return View();
        } 

        [Authorize]
        public IActionResult RedirectAfterLogin()
        {
            if (User.HasClaim(c => c.Type == "Permission" && c.Value == "Dashboard.Admin"))
                return RedirectToAction("Index", "AdminDashboard");

            if (User.HasClaim(c => c.Type == "Permission" && c.Value == "Dashboard.View"))
                return RedirectToAction("Index", "LibrarianDashboard");

            if (User.HasClaim(c => c.Type == "Permission" && c.Value == "Member.Profile"))
                return RedirectToAction("MyProfile", "Member");

            return RedirectToAction("Index");
        }
    }
}
