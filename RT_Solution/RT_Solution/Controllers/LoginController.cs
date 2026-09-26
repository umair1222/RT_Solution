using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using ImplementationLayer.UnitOfWork;
using DataBaseLayer.Models;
using System.Linq;

namespace RT_Solution.Controllers
{
    public class LoginController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public LoginController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // If already logged in, redirect to dashboard
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both username and password.";
                return View();
            }

            // Find user in database
            // Note: In a production app, password should be hashed and compared using a secure method.
            var user = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == password);

            if (user != null)
            {
                if (user.IsActive == false)
                {
                    ViewBag.Error = "Your account is inactive. Please contact administrator.";
                    return View();
                }

                // Store user data in Session
                HttpContext.Session.SetString("UserId", user.UserId.ToString());
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("FullName", $"{user.FirstName} {user.LastName}");
                HttpContext.Session.SetString("Email", user.Email ?? "");
                HttpContext.Session.SetInt32("RoleId", user.RoleId ?? 0);
                HttpContext.Session.SetString("RoleName", user.Role ?? "User");
                HttpContext.Session.SetString("Department", user.Department ?? "");
                HttpContext.Session.SetString("ProfileImage", user.ProfileImage ?? "");
                HttpContext.Session.SetInt32("CompanyId", user.CompanyId ?? 1);
                HttpContext.Session.SetInt32("ShopId", user.ShopId ?? 1);

                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
