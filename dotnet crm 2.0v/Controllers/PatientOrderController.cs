using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_smrs_web_app.Controllers
{
    public class PatientOrderController : Controller
    {
        private readonly AppDbContext _db;

        public PatientOrderController(AppDbContext db)
        {
            _db = db;
        }

        // LOAD PAGE
        public IActionResult Index()
        {
            ViewBag.Items = _db.ItemMasters
                            .Where(x => x.Item_Status == "Active")
                            .ToList();

            var orders = (from o in _db.OrderMasters
                          join c in _db.PatientMasters
                          on o.Customer_Id equals c.CustomerId
                          where o.CancelStatus != "Yes"
                                && c.UserType == "1"
                          select new OrderDropdownVM
                          {
                              OrderId = o.Order_Id,
                              DisplayText = o.Order_Id + "(" + c.Name + ")" + (o.Order_Date.HasValue ? o.Order_Date.Value.ToString("yyyy-MM-dd") : "")
                          }).OrderBy(x => x.OrderId).ToList();

            return View(new CustomerOrderViewModel
            {
                OrderDate = DateTime.Today,
                Customers = _db.PatientMasters
                               .Where(x => x.UserType == "1")
                               .ToList(),
                OrderDropdowns = orders
            });
        }

        // GET DETAILS
        [HttpGet]
        public JsonResult GetPatientDetails(int id)
        {
            var p = _db.PatientMasters.FirstOrDefault(x => x.CustomerId == id);
            return Json(new { address = p?.Address, phone = p?.Phone });
        }

        // SAVE ORDER (same logic)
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

                    Order_Delete_Status = "No",
                    Order_Approve_Status = "Pending",
                    Customer_Type = "Patient",       // ⭐ OPTIONAL CHANGE
                    Order_CreatedBy = "Admin",

                    Remark = model.Remark,
                    PaymentStatus = model.PaymentMode,
                    Gst_Type = model.GstType ?? "Estimated",

                    Shipping_Charges = model.ShippingCharge,
                    Order_Discount_Amt = model.DiscountAmount,
                    Order_Creation_Date = DateTime.Now,

                    Payment_status = "pending",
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
                return Json(new { success = true, message = "Patient order saved!" });
            }
            catch (Exception ex)
            {
                txn.Rollback();
                return Json(new { success = false, message = ex.InnerException?.Message ?? ex.Message });
            }
        }

        // PRINT PATIENT ORDER
        public IActionResult Print(int orderId)
        {
            // Load order via DTO (handles varchar Customer_Id and date)
            var order = _db.Set<OrderMasterDto>()
                           .FromSqlRaw(@"
                               SELECT 
                                   Order_Id,
                                   TRY_CONVERT(varchar(50), Customer_Id) AS Customer_Id,
                                   Order_Date,
                                   Order_Discount_Amt,
                                   Shipping_Charges,
                                   Gst_Type,
                                   PaymentStatus
                               FROM tbl_Order_mst
                               WHERE Order_Id = {0}
                           ", orderId)
                           .AsEnumerable()
                           .FirstOrDefault();
            if (order == null)
                return NotFound();

            // Load items safely from tbl_Order_Details
            var itemsRaw = _db.Set<ItemDetailDto>()
                              .FromSqlRaw(@"
                                  SELECT 
                                      ISNULL(TRY_CONVERT(int, tod.Item_Id), 0) AS ItemId,
                                      ISNULL(im.Item_Name, '') AS Name,
                                      ISNULL(tod.Item_Prescription, '') AS Prescription,
                                      ISNULL(TRY_CONVERT(decimal(18,4), tod.Item_Quantity), 0) AS Quantity,
                                      ISNULL(
                                          COALESCE(
                                              TRY_CONVERT(decimal(18,4), tod.Item_Price),
                                              TRY_CONVERT(decimal(18,4), tod.ptr)
                                          ), 0
                                      ) AS Price,
                                      ISNULL(TRY_CONVERT(decimal(18,4), tod.Item_Gst_Per), 0) AS GstPer,
                                      ISNULL(TRY_CONVERT(decimal(18,4), tod.Item_Igst_Per), 0) AS IgstPer
                                  FROM tbl_Order_Details tod
                                  LEFT JOIN tbl_Item_mst im ON im.Item_Id = TRY_CONVERT(int, tod.Item_Id)
                                  WHERE tod.Order_Id = {0}
                              ", orderId)
                              .AsEnumerable()
                              .ToList();

            var items = itemsRaw
                .Select((d, idx) => new InvoicePrintItemVM
                {
                    SrNo = idx + 1,
                    ItemName = d.Name,
                    Prescription = d.Prescription,
                    Quantity = (int)Math.Round(d.Quantity),
                    UnitPrice = d.Price,
                    TotalBasic = d.Price * d.Quantity,
                    SGSTPer = d.GstPer / 2,
                    SGSTVal = (d.Price * (d.GstPer / 2)) / 100m,
                    CGSTPer = d.GstPer / 2,
                    CGSTVal = (d.Price * (d.GstPer / 2)) / 100m,
                    IGSTPer = d.IgstPer,
                    IGSTVal = (d.Price * d.IgstPer) / 100m,
                    TotalAmount = d.Price * d.Quantity // basic only (no tax) for patient order print
                })
                .ToList();

            var totalAmount = items.Sum(x => x.TotalAmount);
            var totalQty = items.Sum(x => x.Quantity);

            // Calculate final amount: (TotalItems + Shipping) - Discount
            // Note: Patient orders usually have tax=0, but if items have tax, logic might differ.
            // Assuming TotalAmount is basic sum.
            decimal shipping = order.Shipping_Charges ?? 0;
            decimal discount = order.Order_Discount_Amt ?? 0;
            decimal finalAmount = (totalAmount + shipping) - discount;

            PatientMaster customer = null;
            if (int.TryParse(order.Customer_Id, out var custId))
            {
                customer = _db.PatientMasters.FirstOrDefault(x => x.CustomerId == custId);
            }

            string stateName = null;
            string cityName = null;
            if (customer != null)
            {
                if (!string.IsNullOrWhiteSpace(customer.State))
                {
                    stateName = _db.AllStates
                                   .AsEnumerable()
                                   .FirstOrDefault(s => s.state_code?.ToString() == customer.State)
                                   ?.state_name;
                }

                if (!string.IsNullOrWhiteSpace(customer.City))
                {
                    cityName = _db.AllCities
                                   .AsEnumerable()
                                   .FirstOrDefault(c => c.city_code?.ToString() == customer.City)
                                   ?.city_name;
                }
            }

            ViewBag.OrderId = orderId;
            ViewBag.TotalAmount = totalAmount;
            ViewBag.TotalQty = totalQty;
            ViewBag.Customer = customer;
            ViewBag.Items = items;
            ViewBag.OrderDate = order.Order_Date;
            ViewBag.PaymentStatus = order.PaymentStatus;
            ViewBag.StateName = stateName ?? customer?.State;
            ViewBag.City = cityName ?? customer?.City;

            ViewBag.ShippingCharge = shipping;
            ViewBag.DiscountAmount = discount;
            ViewBag.FinalAmount = finalAmount;

            return View("Print");
        }
    }
}
