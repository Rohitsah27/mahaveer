using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_smrs_web_app.Controllers
{
    public class CategoryMasterController : Controller
    {
        private readonly AppDbContext _db;

        public CategoryMasterController(AppDbContext db)
        {
            _db = db;
        }

        // LIST
        public IActionResult Index()
        {
            return View(_db.Categories.ToList());
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(Category model)
        {
            model.Creation_Date = DateTime.Now;
            model.Created_By = "Admin";
            model.Status = "Active";

            _db.Categories.Add(model);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var cat = _db.Categories.Find(id);
            if (cat == null) return NotFound();
            return View(cat);
        }

        // EDIT - POST
        [HttpPost]
        public IActionResult Edit(Category model)
        {
            var cat = _db.Categories.Find(model.Cat_Id);
            if (cat == null) return NotFound();

            cat.Cat_Name = model.Cat_Name;
            cat.Status = model.Status;

            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
