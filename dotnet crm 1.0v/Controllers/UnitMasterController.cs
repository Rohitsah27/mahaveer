using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_smrs_web_app.Controllers
{
    public class UnitMasterController : Controller
    {
        private readonly AppDbContext _db;

        public UnitMasterController(AppDbContext db)
        {
            _db = db;
        }

        // LIST
        public IActionResult Index()
        {
            return View(_db.Units.ToList());  // ✅ NO CAST ERROR NOW
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(Unit model)
        {
            model.Unit_CreationDate = DateTime.Now;
            model.Unit_CreatedBy = "Admin";
            model.Unit_Status = "Active";   // ✅ STRING

            _db.Units.Add(model);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var unit = _db.Units.Find(id);
            if (unit == null) return NotFound();
            return View(unit);
        }

        // EDIT - POST
        [HttpPost]
        public IActionResult Edit(Unit model)
        {
            var unit = _db.Units.Find(model.Unit_id);
            if (unit == null) return NotFound();

            unit.Unit_Name = model.Unit_Name;
            unit.Unit_Status = model.Unit_Status;

            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
