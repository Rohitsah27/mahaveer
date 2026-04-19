using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_smrs_web_app.Controllers
{
    public class ItemMasterController : Controller
    {
        private readonly AppDbContext _db;

        public ItemMasterController(AppDbContext db)
        {
            _db = db;
        }

        // LIST
        public IActionResult Index()
        {
            return View(_db.ItemMasters.ToList());
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(ItemMaster model)
        {
            model.Item_Creation_Date = DateTime.Now;
            model.Item_Status = "Active";

            _db.ItemMasters.Add(model);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT - GET
        public IActionResult Edit(int id)
        {
            var item = _db.ItemMasters.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // EDIT - POST
        [HttpPost]
        public IActionResult Edit(ItemMaster model)
        {
            var item = _db.ItemMasters.Find(model.Item_Id);
            if (item == null) return NotFound();

            item.Category_Id = model.Category_Id;
            item.Unit_Id = model.Unit_Id;
            item.Item_Name = model.Item_Name;
            item.Item_Desc = model.Item_Desc;
            item.Item_Price = model.Item_Price;
            item.Item_Modify_Date = DateTime.Now;

            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
