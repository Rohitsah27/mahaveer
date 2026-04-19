using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_smrs_web_app.Controllers
{
    public class OrderReportController : Controller
    {
        private readonly AppDbContext _db;

        public OrderReportController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index(
            string customerType = "",
            string customerId = "",
            string phone = "",
            string orderNo = "",
            string pin = "",
            int page = 1,
            int pageSize = 20)
        {
            try
            {
                // Step 1: Start with OrderMasters and include Customer
                var query = _db.OrderMasters.Include(o => o.Customer).AsQueryable();

                // Apply Filters on the base entities
                if (!string.IsNullOrEmpty(customerType))
                {
                    // Check both Order.Customer_Type and Customer.UserType for robustness
                    query = query.Where(o => o.Customer_Type == customerType || (o.Customer != null && o.Customer.UserType == customerType));
                }

                if (!string.IsNullOrEmpty(customerId) && int.TryParse(customerId, out int cid))
                {
                    query = query.Where(o => o.Customer_Id == cid);
                }

                if (!string.IsNullOrEmpty(phone))
                {
                    query = query.Where(o => o.Customer != null && o.Customer.Phone != null && o.Customer.Phone.Contains(phone));
                }

                if (!string.IsNullOrEmpty(pin))
                {
                    query = query.Where(o => o.Customer != null && o.Customer.Pin != null && o.Customer.Pin.Contains(pin));
                }

                if (!string.IsNullOrEmpty(orderNo))
                {
                    if (int.TryParse(orderNo, out int oid))
                        query = query.Where(o => o.Order_Id == oid);
                    else
                    {
                        string orderNoStr = orderNo;
                        query = query.Where(o => o.Order_Id.ToString().Contains(orderNoStr));
                    }
                }

                // Pagination
                int totalCount = query.Count();
                int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var orders = query
                    .OrderByDescending(o => o.Order_Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Step 2: Build ViewModels
                var viewModels = orders.Select(o => new OrderReportViewModel
                {
                    Order = o,
                    Customer = o.Customer ?? new PatientMaster
                    {
                        Name = "Deleted Customer",
                        Phone = "N/A",
                        Email = "N/A",
                        UserType = "0"
                    },
                    TotalAmount = CalculateTotalAmount(o.Order_Id),
                    PaidAmount = CalculatePaidAmount(o.Order_Id),
                    RemainingAmount = CalculateRemainingAmount(o.Order_Id),
                    ConsignmentNo = GetConsignmentNo(o.Order_Id)
                }).ToList();

                // ViewBag
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.TotalCount = totalCount;
                ViewBag.CustomerType = customerType;
                ViewBag.CustomerId = customerId;
                ViewBag.Phone = phone;
                ViewBag.OrderNo = orderNo;
                ViewBag.Pin = pin;

                return View(viewModels);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return View(new List<OrderReportViewModel>());
            }
        }

        // Keep all your existing methods below (GetCustomersByType, GetOrderDetails, ReOrder, CancelOrder)
        // They are fine as-is. Only Index was broken.

        [HttpGet]
        public JsonResult GetCustomersByType(string userType)
        {
            if (string.IsNullOrEmpty(userType)) return Json(new List<object>());

            var customers = _db.PatientMasters
                .Where(p => p.UserType == userType)
                .Take(100)
                .Select(p => new
                {
                    id = p.CustomerId.ToString(),
                    name = p.Name ?? "No Name",
                    phone = p.Phone ?? ""
                   

                })
                .ToList();

            return Json(customers);
        }

        [HttpGet]
        public JsonResult GetOrderDetails(int orderId)
        {
            var order = _db.OrderMasters
                .Include(o => o.OrderDetails!)
                    .ThenInclude(d => d!.Item)
                .FirstOrDefault(o => o.Order_Id == orderId);

            if (order == null)
                return Json(new { success = false, message = "Order not found" });

            var customer = _db.PatientMasters
                .FirstOrDefault(c => c.CustomerId == order.Customer_Id);

            var orderDetails = order.OrderDetails?.Select(d => new
            {
                itemName = d.Item?.Item_Name ?? "Unknown Item",
                quantity = d.Item_Quantity ?? 0,
                price = d.Item_Price ?? 0m,
                total = (d.Item_Quantity ?? 0) * (d.Item_Price ?? 0m)
            }).Cast<object>().ToList() ?? new List<object>();

            var netAmount = CalculateTotalAmount(order.Order_Id);

            return Json(new
            {
                success = true,
                orderId = order.Order_Id,
                orderDate = order.Order_Date?.ToString("dd/MM/yyyy") ?? "N/A",
                customerName = customer?.Name ?? "N/A",
                customerPhone = customer?.Phone ?? "N/A",
                customerEmail = customer?.Email ?? "N/A",
                customerAddress = customer?.Address ?? "N/A",
                paymentMode = order.Payment_status ?? "Pending",
                gstType = order.Gst_Type ?? "N/A",
                totalAmount = netAmount,
                discount = order.Order_Discount_Amt ?? 0,
                shipping = order.Shipping_Charges ?? 0,
                netAmount = netAmount,
                orderDetails
            });
        }

        [HttpPost]
        public JsonResult ReOrder(int orderId)
        {
            try
            {
                var original = _db.OrderMasters
                    .Include(o => o.OrderDetails)
                    .FirstOrDefault(o => o.Order_Id == orderId);

                if (original == null)
                    return Json(new { success = false, message = "Order not found" });

                var newOrder = new OrderMaster
                {
                    Order_Date = DateTime.Now,
                    Customer_Id = original.Customer_Id,
                    Customer_Type = original.Customer_Type,
                    Order_CreatedBy = User.Identity?.Name ?? "System",
                    Gst_Type = original.Gst_Type,
                    PaymentStatus = "Pending",
                    Payment_status = "Pending",
                    Order_Creation_Date = DateTime.Now,
                    Order_Discount_Amt = original.Order_Discount_Amt,
                    Shipping_Charges = original.Shipping_Charges,
                    Remark = $"Re-order of #{original.Order_Id}",
                    Order_Approve_Status = "Pending",
                    Order_Delete_Status = "Active"
                };

                _db.OrderMasters.Add(newOrder);
                _db.SaveChanges();

                if (original.OrderDetails != null)
                {
                    foreach (var d in original.OrderDetails)
                    {
                        _db.OrderDetails.Add(new OrderDetails
                        {
                            Order_Id = newOrder.Order_Id,
                            Item_Id = d.Item_Id,
                            Item_Quantity = d.Item_Quantity,
                            Item_Price = d.Item_Price,
                            Item_Prescription = d.Item_Prescription,
                            Item_Gst_Per = d.Item_Gst_Per,
                            ptr = d.ptr,
                            cdper = d.cdper
                        });
                    }
                    _db.SaveChanges();
                }

                return Json(new { success = true, newOrderId = newOrder.Order_Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult CancelOrder(int orderId, string cancelReason)
        {
            try
            {
                var order = _db.OrderMasters.Find(orderId);
                if (order == null)
                    return Json(new { success = false, message = "Order not found" });

                order.CancelStatus = "Cancelled";
                order.CancelReason = cancelReason;
                order.Status_Update_Date = DateTime.Now;
                _db.SaveChanges();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private decimal CalculateTotalAmount(int orderId)
        {
            try
            {
                var totalAmountQuery = _db.Set<AmountDto>()
                    .FromSqlRaw(@"
                        SELECT 
                           CAST(
                            (
                                SELECT ISNULL(SUM(
                                    ISNULL(TRY_CONVERT(decimal(18,4), Item_Price), 0) * 
                                    ISNULL(TRY_CONVERT(decimal(18,4), Item_Quantity), 0)
                                ),0)
                                FROM tbl_Order_Details 
                                WHERE Order_Id = {0}
                            ) 
                            + ISNULL(TRY_CONVERT(decimal(18,4), Shipping_Charges),0) 
                            - ISNULL(TRY_CONVERT(decimal(18,4), Order_Discount_Amt),0) 
                           AS decimal(18,2)) AS Amount
                        FROM tbl_Order_mst 
                        WHERE Order_Id = {0}
                    ", orderId);

                var totalRes = totalAmountQuery.AsEnumerable().FirstOrDefault();
                return totalRes?.Amount ?? 0m;
            }
            catch
            {
                return 0m;
            }
        }

        private decimal CalculatePaidAmount(int orderId)
        {
            try
            {
                var paidQuery = _db.Set<AmountDto>()
                    .FromSqlRaw(@"
                        SELECT ISNULL(SUM(pamount),0) AS Amount
                        FROM tbl_paymentDetails
                        WHERE invoiceid = {0} AND isdelete = 'No'
                    ", orderId.ToString());

                var res = paidQuery.AsEnumerable().FirstOrDefault();
                return res?.Amount ?? 0m;
            }
            catch
            {
                return 0m;
            }
        }

        private decimal CalculateRemainingAmount(int orderId)
            => CalculateTotalAmount(orderId) - CalculatePaidAmount(orderId);

        private string GetConsignmentNo(int orderId)
            => $"TRACK-{orderId:D6}";
    }
}