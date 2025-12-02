using Microsoft.AspNetCore.Mvc;
using Deliverable_3___CodeLinkSolutions.Models;

namespace Deliverable_3___CodeLinkSolutions.Controllers
{
    public class AuthController : Controller
    {
        // Hardcoded admin credentials (for demo purposes only)
        private static readonly AdminUser Admin = new()
        {
            Username = "CodeLinkAdmin",
            Password = "password123cs"
        };

        // Display login form
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Handle login request
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // Validate credentials
            if (username == Admin.Username && password == Admin.Password)
            {
                // Save admin session on successful login
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Index", "Employee");
            }

            // Show error message if login fails
            ViewBag.Error = "Invalid credentials";
            return View();
        }

        // Clear session and log out admin
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
