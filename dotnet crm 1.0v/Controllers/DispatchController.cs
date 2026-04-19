using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_smrs_web_app.Controllers
{
    public class DispatchController : Controller
    {
        private readonly AppDbContext _db;

        public DispatchController(AppDbContext db)
        {
            _db = db;
        }

        // ================= LIST + FORM =================
        public IActionResult Index(string search = "", int page = 1, int pageSize = 50, string customerType = "Customer")
        {
            var query = _db.DispatchedDetails.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                    (x.consignment_No != null && x.consignment_No.Contains(search)) ||
                    (x.Sender_Name != null && x.Sender_Name.Contains(search)));
            }

            // --- FILTER BY CUSTOMER TYPE ---
            if (!string.IsNullOrEmpty(customerType) && customerType != "All")
            {
                // Map UI labels to DB values
                var dbTypes = new List<string>();
                if (customerType == "Customer") dbTypes.AddRange(new[] { "3", "Retail", "Customer" });
                else if (customerType == "Distributor") dbTypes.AddRange(new[] { "2", "Distributor" });
                else if (customerType == "Patient") dbTypes.AddRange(new[] { "1", "Patient" });

                var orderIdsOfType = _db.OrderMasters
                                        .Where(o => dbTypes.Contains(o.Customer_Type))
                                        .Select(o => o.Order_Id.ToString());

                query = query.Where(x => orderIdsOfType.Contains(x.Order_Id));
            }

            int totalCount = query.Count();
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            page = page < 1 ? 1 : (page > totalPages && totalPages > 0 ? totalPages : page);

            var dispatches = query
                                .OrderByDescending(x => x.Creation_Date)
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

            // --- JOIN LOGIC FOR DISPLAY ---
            // 1. Get all Order IDs from dispatches
            var parsedOrderIds = new List<int>();
            foreach (var d in dispatches)
            {
                if (int.TryParse(d.Order_Id, out int id)) parsedOrderIds.Add(id);
            }

            // 2. Fetch related Orders
            var relatedOrders = _db.OrderMasters
                                   .Where(o => parsedOrderIds.Contains(o.Order_Id))
                                   .Select(o => new { o.Order_Id, o.Customer_Id, o.Customer_Type })
                                   .ToList();

            // 3. Fetch related Customers
            var customerIds = relatedOrders.Select(o => o.Customer_Id).Distinct().ToList();
            var customers = _db.PatientMasters
                               .Where(p => customerIds.Contains(p.CustomerId))
                               .Select(p => new { p.CustomerId, p.Name, p.UserType })
                               .ToList();

            // 4. Build List Items
            var listItems = new List<DispatchListItem>();

            foreach (var d in dispatches)
            {
                var item = new DispatchListItem
                {
                    D_Id = d.D_Id,
                    Order_Id = d.Order_Id,
                    D_Date = d.D_Date,
                    Send_By = d.Send_By ?? "",
                    Sender_Name = d.Sender_Name ?? "",
                    Sender_Url = d.Sender_Url ?? "",
                    Consignment_No = d.consignment_No ?? "",
                    Remark = d.Remark ?? "",
                    CustomerType = "",
                    Name = ""
                };

                if (int.TryParse(d.Order_Id, out int oid))
                {
                    var order = relatedOrders.FirstOrDefault(o => o.Order_Id == oid);
                    if (order != null)
                    {
                        // Robust mapping for Customer Type
                        string dbType = (order.Customer_Type ?? "").Trim();
                        if (dbType == "3" || dbType.Equals("Retail", StringComparison.OrdinalIgnoreCase) || dbType.Equals("Customer", StringComparison.OrdinalIgnoreCase))
                        {
                            item.CustomerType = "Customer";
                        }
                        else if (dbType == "2" || dbType.Equals("Distributor", StringComparison.OrdinalIgnoreCase))
                        {
                            item.CustomerType = "Distributor";
                        }
                        else if (dbType == "1" || dbType.Equals("Patient", StringComparison.OrdinalIgnoreCase))
                        {
                            item.CustomerType = "Patient";
                        }
                        else
                        {
                            item.CustomerType = dbType;
                        }

                        var cust = customers.FirstOrDefault(c => c.CustomerId == order.Customer_Id);
                        if (cust != null)
                        {
                            item.Name = cust.Name ?? "";
                            // Use UserType from customer master to override if available
                            string uType = (cust.UserType ?? "").Trim();
                            if (uType == "3") item.CustomerType = "Customer";
                            else if (uType == "2") item.CustomerType = "Distributor";
                            else if (uType == "1") item.CustomerType = "Patient";
                        }
                        else
                        {
                            // If customer record is missing, don't show the ID pattern
                            item.Name = "Unknown Customer"; 
                        }
                    }
                }
                listItems.Add(item);
            }

            return View(new DispatchViewModel
            {
                D_Date = DateTime.Today,
                Orders = new List<OrderMaster>(), // Optimized: Removed large table load
                DispatchListItems = listItems,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalCount = totalCount,
                PageSize = pageSize,
                SearchTerm = search,
                SelectedCustomerType = customerType
            });
        }

        // ================= SAVE / UPDATE =================
        [HttpPost]
        public IActionResult Save(DispatchViewModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.Order_Id))
                {
                    return Json(new { success = false, message = "Please select an Order ID." });
                }

                if (model.D_Id != null && model.D_Id > 0)
                {
                    // UPDATE
                    var existing = _db.DispatchedDetails.Find(model.D_Id);
                    if (existing == null)
                    {
                        return Json(new { success = false, message = "Dispatch record not found." });
                    }

                    existing.Order_Id = model.Order_Id;
                    existing.D_Date = model.D_Date;
                    existing.Send_By = model.Send_By;
                    existing.Sender_Name = model.Sender_Name;
                    existing.consignment_No = model.consignment_No;
                    existing.Sender_Url = model.Sender_Url;
                    existing.Remark = model.Remark;
                    // Creation_Date and Created_by remain unchanged or updated if needed

                    _db.SaveChanges();
                    return Json(new { success = true, message = "Dispatch details updated successfully" });
                }
                else
                {
                    // INSERT
                    // Check if order already dispatched
                    bool exists = _db.DispatchedDetails.Any(x => x.Order_Id == model.Order_Id);
                    if (exists)
                    {
                        return Json(new { success = false, message = "This Order ID has already been dispatched." });
                    }

                    var dispatch = new DispatchedDetails
                    {
                        Order_Id = model.Order_Id,
                        D_Date = model.D_Date,
                        Creation_Date = DateTime.Now,
                        Send_By = model.Send_By,
                        Sender_Name = model.Sender_Name,
                        consignment_No = model.consignment_No,
                        Sender_Url = model.Sender_Url,
                        Remark = model.Remark,
                        Created_by = "Admin"
                    };

                    _db.DispatchedDetails.Add(dispatch);
                    _db.SaveChanges();

                    return Json(new { success = true, message = "Order dispatched successfully" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ================= GET SINGLE DISPATCH (FOR EDIT) =================
        [HttpGet]
        public IActionResult GetDispatch(int id)
        {
            var d = _db.DispatchedDetails.Find(id);
            if (d == null) return Json(null);
            
            // We also need to fetch the Customer Type and Customer ID to populate dropdowns
            // This requires a join or lookup. 
            // 1. Find Order -> Customer_Id, Customer_Type
            // 2. Return mixed object
            
            // Since Order_Id is string in DispatchedDetails, we parse it
            int orderIdInt = 0;
            int.TryParse(d.Order_Id, out orderIdInt);

            var order = _db.OrderMasters.FirstOrDefault(x => x.Order_Id == orderIdInt);
            string customerType = "";
            int? customerId = null;

            if (order != null)
            {
                customerId = order.Customer_Id;
                // Map DB Customer_Type to UI value
                // Robust mapping for Customer Type
                string dbType = (order.Customer_Type ?? "").Trim();
                if (dbType == "3" || dbType.Equals("Retail", StringComparison.OrdinalIgnoreCase) || dbType.Equals("Customer", StringComparison.OrdinalIgnoreCase))
                {
                    customerType = "Customer";
                }
                else if (dbType == "2" || dbType.Equals("Distributor", StringComparison.OrdinalIgnoreCase))
                {
                    customerType = "Distributor";
                }
                else if (dbType == "1" || dbType.Equals("Patient", StringComparison.OrdinalIgnoreCase))
                {
                    customerType = "Patient";
                }
                else
                {
                    customerType = "Patient"; // Fallback
                }
            }

            return Json(new
            {
                d_Id = d.D_Id,
                order_Id = d.Order_Id,
                d_Date = d.D_Date.ToString("yyyy-MM-dd"),
                send_By = d.Send_By,
                sender_Name = d.Sender_Name,
                consignment_No = d.consignment_No,
                sender_Url = d.Sender_Url,
                remark = d.Remark,
                // Extra fields for UI population
                customerType = customerType,
                customerId = customerId
            });
        }

        // ================= DELETE =================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var d = _db.DispatchedDetails.Find(id);
            if (d == null) return Json(false);

            _db.DispatchedDetails.Remove(d);
            _db.SaveChanges();

            return Json(true);
        }

        // ================= VIEW =================
        public IActionResult ViewDispatch(int id)
        {
            var d = _db.DispatchedDetails.FirstOrDefault(x => x.D_Id == id);
            return View(d);
        }


        // ================= GET CUSTOMERS / PATIENTS / DISTRIBUTORS =================
        [HttpGet]
        public IActionResult GetPersons(string type)
        {
            string userType = "1"; // Default Patient
            if (type == "Customer") userType = "3";
            else if (type == "Distributor") userType = "2";
            
            var data = _db.PatientMasters
                          .AsNoTracking()
                          .Where(x => x.UserType == userType)
                          .OrderBy(x => x.Name)
                          .Select(x => new { x.CustomerId, x.Name })
                          .ToList();

            return Json(data);
        }

        // ================= GET ORDERS BY CUSTOMER =================
        [HttpGet]
        public IActionResult GetOrdersByCustomer(int? customerId, string type)
        {
            if (customerId == null)
                return Json(new List<object>());

            // Map UI type → DB value
            string customerType = "1";
            if (type == "Customer") customerType = "3";
            else if (type == "Distributor") customerType = "2";

            var customerName = _db.PatientMasters
                                  .Where(p => p.CustomerId == customerId)
                                  .Select(p => p.Name)
                                  .FirstOrDefault() ?? "";

            // Optimized Query: 
            // 1. Fetch potential Order IDs for this specific customer only
            var potentialOrders = _db.OrderMasters
                                     .AsNoTracking()
                                     .Where(x => x.Customer_Id == customerId && x.CancelStatus != "Yes")
                                     .Select(x => new { x.Order_Id, x.Order_Date })
                                     .ToList();

            // 2. Convert to string IDs for comparison with DispatchedDetails
            var orderIdsAsStrings = potentialOrders.Select(x => x.Order_Id.ToString()).ToList();

            // 3. Find which of these SPECIFIC orders are already dispatched
            var dispatchedIdsForThisCustomer = _db.DispatchedDetails
                                                 .AsNoTracking()
                                                 .Where(d => orderIdsAsStrings.Contains(d.Order_Id))
                                                 .Select(d => d.Order_Id)
                                                 .ToList();

            // 4. Return only the non-dispatched ones
            var orders = potentialOrders
                           .Where(x => !dispatchedIdsForThisCustomer.Contains(x.Order_Id.ToString()))
                           .Select(x => new
                           {
                               order_Id = x.Order_Id,
                               orderText = $"{x.Order_Id} ({customerName}) {(x.Order_Date.HasValue ? x.Order_Date.Value.ToString("yyyy-MM-dd") : "")}"
                           })
                           .OrderBy(x => x.order_Id)
                           .ToList();

            return Json(orders);
        }




    }
}
