using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace dotnet_smrs_web_app.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // ======================
        // LOGIN PAGE
        // ======================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ======================
        // LOGIN POST
        // ======================
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _db.UserMasters
                .FirstOrDefault(u =>
                    u.UName == model.UName &&
                    u.Pwd == model.Pwd &&
                    u.IsDelete != "1"
                );

            if (user == null)
            {
                ViewBag.Error = "Invalid Username or Password";
                return View(model);
            }

            // Store session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserName", user.Name ?? "");
            HttpContext.Session.SetString("UserType", user.UserType ?? "");

            return RedirectToAction("Index", "UserMaster");
        }

        // ======================
        // LOGOUT
        // ======================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
