using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace dotnet_smrs_web_app.Controllers
{
    public class CancelOrderController : Controller
    {
        private readonly AppDbContext _db;

        public CancelOrderController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetCustomers(string type)
        {
            string userType = "1"; // Default Patient
            if (type == "Customer") userType = "3";
            else if (type == "Distributor") userType = "2";
            else if (type == "Patient") userType = "1";

            var data = _db.PatientMasters
                          .Where(x => x.UserType == userType) 
                          .OrderBy(x => x.CustomerId)
                          .Select(x => new {
                              id = x.CustomerId,
                              text = x.Name + " (" + (x.Phone ?? "No Phone") + ")"
                          })
                          .ToList();

            return Json(data);
        }

        [HttpGet]
        public JsonResult GetOrders(int customerId)
        {
            // Fetch only non-canceled orders
            var orders = _db.OrderMasters
                            .Where(o => o.Customer_Id == customerId && o.CancelStatus != "Yes")
                            .Select(o => new {
                                id = o.Order_Id,
                                text = o.Order_Id.ToString()
                            })
                            .OrderBy(o => o.id)
                            .ToList();

            return Json(orders);
        }

        [HttpGet]
        public JsonResult GetCanceledOrderList()
        {
            var canceledOrders = (from order in _db.OrderMasters
                                  join customer in _db.PatientMasters
                                  on order.Customer_Id equals customer.CustomerId into cj
                                  from customer in cj.DefaultIfEmpty()
                                  where order.CancelStatus == "Yes"
                                  select new
                                  {
                                      OrderId = order.Order_Id,
                                      CustomerName = customer != null ? customer.Name : "Unknown",
                                      CustomerType = order.Customer_Type,
                                      OrderDate = order.Order_Date.HasValue ? order.Order_Date.Value.ToString("dd/MM/yyyy") : "",
                                      CancelReason = order.CancelReason,
                                      CancelDate = order.Status_Update_Date.HasValue ? order.Status_Update_Date.Value.ToString("dd/MM/yyyy") : ""
                                  })
                                  .OrderByDescending(x => x.OrderId)
                                  .ToList();

            return Json(canceledOrders);
        }

        [HttpPost]
        public IActionResult CancelOrder([FromBody] CancelOrderViewModel model)
        {
            if (model == null || model.OrderId == 0)
            {
                 return Json(new { success = false, message = "Please select an order." });
            }

            var order = _db.OrderMasters.FirstOrDefault(o => o.Order_Id == model.OrderId);
            if (order == null)
            {
                return Json(new { success = false, message = "Order not found." });
            }

            using var transaction = _db.Database.BeginTransaction();
            try
            {
                // Update Order
                order.CancelStatus = "Yes";
                order.CancelReason = model.Reason;
                order.Status_Update_Date = DateTime.Now;
                
                _db.OrderMasters.Update(order);

                // Update Invoices using Raw SQL to avoid Entity Mapping issues (Inv_Id might be varchar in DB)
                // This prevents "Unable to cast object of type 'System.String' to type 'System.Int32'" error during materialization
                var sql = "UPDATE tbl_Invoice_mst SET Inv_Delete_Status = 'Yes', Status_Update_Date = GETDATE() WHERE Order_Id = {0}";
                _db.Database.ExecuteSqlRaw(sql, model.OrderId);

                _db.SaveChanges();
                transaction.Commit();
                return Json(new { success = true, message = "Order and related invoice cancelled successfully." });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
    }
}
