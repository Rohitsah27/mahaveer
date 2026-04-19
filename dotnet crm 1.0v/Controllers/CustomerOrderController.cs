using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_smrs_web_app.Controllers
{
    public class CustomerOrderController : Controller
    {
        private readonly AppDbContext _db;

        public CustomerOrderController(AppDbContext db)
        {
            _db = db;
        }

        // LOAD PAGE
        public IActionResult Index()
        {
            // ✅ LOAD ITEMS FOR DROPDOWN
            ViewBag.Items = _db.ItemMasters
                            .Where(x => x.Item_Status == "Active")
                            .ToList();

            var orders = (from o in _db.OrderMasters
                          join c in _db.PatientMasters
                          on o.Customer_Id equals c.CustomerId
                          where o.CancelStatus != "Yes"
                                && c.UserType == "3"
                          select new OrderDropdownVM
                          {
                              OrderId = o.Order_Id,
                              DisplayText = o.Order_Id + "(" + c.Name + ")" + (o.Order_Date.HasValue ? o.Order_Date.Value.ToString("yyyy-MM-dd") : "")
                          }).OrderBy(x => x.OrderId).ToList();

            return View(new CustomerOrderViewModel
            {
                OrderDate = DateTime.Today,
                Customers = _db.PatientMasters
                            .Where(x => x.UserType == "3")
                            .ToList(),
                OrderDropdowns = orders
            });
        }



        // GET CUSTOMER DETAILS
        [HttpGet]
        public JsonResult GetCustomerDetails(int id)
        {
            var c = _db.PatientMasters.FirstOrDefault(x => x.CustomerId == id);
            return Json(new { address = c?.Address, phone = c?.Phone });
        }

        [HttpPost]
public IActionResult Save(CustomerOrderViewModel model)
{
    using var txn = _db.Database.BeginTransaction();

    try
    {
       var order = new OrderMaster
{
    Order_Date = model.OrderDate,
    Customer_Id = model.CustomerId,

    Order_Delete_Status = "No",              // always No
    Order_Approve_Status = "Pending",        // default
    Customer_Type = "Retail",                // or Wholesale? You decide
    Order_CreatedBy = "Admin",               // or User.Identity.Name

    Remark = model.Remark,                   // FIXED (was missing)

    PaymentStatus = model.PaymentMode,
    Gst_Type = model.GstType ?? "Estimated", // FIXED, you had NULL values

    Shipping_Charges = model.ShippingCharge,
    Order_Discount_Amt = model.DiscountAmount,
    Order_Creation_Date = DateTime.Now,

    Payment_status = "pending",

    // DEFAULT STATUS FIELDS (your DB uses these)
    return_Status = "pending",
    return_remark = "",
    CancelStatus = "No",
    CancelReason = ""
};


        _db.OrderMasters.Add(order);
        _db.SaveChanges();

        foreach (var item in model.Items)
        {
            _db.OrderDetails.Add(new OrderDetails
            {
                Order_Id = order.Order_Id,
                Order_details_Date = DateTime.Now,
                Item_Id = item.Item_Id,
                Item_Quantity = item.Quantity,
                Item_Price = item.Price,
                Item_Prescription = "Na",
                Item_Gst_Per = 0,
                Item_Igst_Per = 0
            });
        }

        _db.SaveChanges();
        txn.Commit();

        return Json(new { success = true, message = "Order saved successfully!" });
    }
    catch (Exception ex)
{
    txn.Rollback();
    return Json(new
    {
        success = false,
        message = ex.InnerException?.Message ?? ex.Message
    });
}

}

    }
}
