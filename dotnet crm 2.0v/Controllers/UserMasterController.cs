using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace dotnet_smrs_web_app.Controllers
{
    public class UserMasterController : Controller
    {
        private readonly AppDbContext _db;

        public UserMasterController(AppDbContext db)
        {
            _db = db;
        }

        // ================== AUTH CHECK ==================
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        // ================== LIST ==================
        public IActionResult Index()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var users = _db.UserMasters
                           .Where(x => x.IsDelete == "0" || x.IsDelete == null || x.IsDelete == "")
                           .ToList();

            return View(users);
        }

        // ================== CREATE (GET) ==================
        [HttpGet]
        public IActionResult Create()
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            return View();
        }

        // ================== CREATE (POST) ==================
        [HttpPost]
        public IActionResult Create(UserMaster model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            model.CreatedOn = DateTime.Now;
            model.IsDelete = "0"; // active

            _db.UserMasters.Add(model);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // ================== EDIT (GET) ==================
        public IActionResult Edit(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var user = _db.UserMasters.FirstOrDefault(x => x.UserId == id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // ================== EDIT (POST) ==================
        [HttpPost]
        public IActionResult Edit(UserMaster model)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            model.ModifiedOn = DateTime.Now;

            if (string.IsNullOrEmpty(model.IsDelete))
                model.IsDelete = "0";

            _db.UserMasters.Update(model);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // ================== DELETE (SOFT DELETE) ==================
        public IActionResult Delete(int id)
        {
            if (!IsLoggedIn())
                return RedirectToAction("Login", "Account");

            var user = _db.UserMasters.FirstOrDefault(x => x.UserId == id);
            if (user == null)
                return NotFound();

            user.IsDelete = "1";
            user.ModifiedOn = DateTime.Now;

            _db.UserMasters.Update(user);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
