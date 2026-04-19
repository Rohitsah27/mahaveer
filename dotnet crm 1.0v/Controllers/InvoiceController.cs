using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace dotnet_smrs_web_app.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<InvoiceController> _logger;

        public InvoiceController(AppDbContext db, ILogger<InvoiceController> logger)
        {
            _db = db;
            _logger = logger;
        }

        // ================= LOAD PAGE =================
       public IActionResult Index()
        {
            var orders = (from o in _db.OrderMasters
              join c in _db.PatientMasters
              on o.Customer_Id equals c.CustomerId
              where o.Order_Delete_Status == "No"
              && !_db.InvoiceMasters.Any(inv => inv.Order_Id == o.Order_Id)
              && c.UserType == "3"
              select new OrderDropdownVM
              {
                  OrderId = o.Order_Id,
                  DisplayText = o.Order_Id + " (" + c.Name + ")"
              })
              .OrderBy(x => x.OrderId)
              .ToList();


            // Load Invoice List 1 (GST Invoice - UserType 3)
            var invoiceList1 = (from inv in _db.InvoiceMasters
                    join o in _db.OrderMasters on inv.Order_Id equals o.Order_Id
                    join c in _db.PatientMasters on o.Customer_Id equals c.CustomerId
                    where c.UserType == "3"
                    select new InvoiceDropdownVM
                    {
                        Id = inv.Inv_Id,
                        Name = inv.Inv_Id + "(" + c.Name + ")"
                    })
                    .OrderBy(x => x.Id)
                    .ToList();


            // Load Invoice List 2 (Estimate Invoice - UserType 3) - Assuming same logic for now as Views are not available
            // In reference, both use usertype='3'. Differentiating logic might be in the View definition which we don't have.
            // For now, I will use the same list or a similar logic if there's a differentiator.
           var invoiceList2 = (from inv in _db.InvoiceMasters
                    join o in _db.OrderMasters on inv.Order_Id equals o.Order_Id
                    join c in _db.PatientMasters on o.Customer_Id equals c.CustomerId
                    where c.UserType == "3"
                    select new InvoiceDropdownVM
                    {
                        Id = inv.Inv_Id,
                        Name = inv.Inv_Id + "(" + c.Name + ")"
                    })
                    .OrderBy(x => x.Id)
                    .ToList();



            return View(new InvoiceViewModel
            {
                InvoiceDate = DateTime.Today,
                OrderDropdowns = orders,
                InvoiceList1 = invoiceList1,
                InvoiceList2 = invoiceList2
            });
        }

        public IActionResult Patient()
        {
            var orders = (from o in _db.OrderMasters
                          join c in _db.PatientMasters
                          on o.Customer_Id equals c.CustomerId
                          where o.CancelStatus != "Yes"
                          && !_db.InvoiceMasters.Any(inv => inv.Order_Id == o.Order_Id)
                          && c.UserType == "1"
                          select new OrderDropdownVM
                          {
                              OrderId = o.Order_Id,
                              DisplayText = o.Order_Id + "(" + c.Name + ")" + (o.Order_Date.HasValue ? o.Order_Date.Value.ToString("yyyy-MM-dd") : "")
                          }).OrderBy(x => x.OrderId).ToList();

            List<InvoiceDropdownVM> gstInvoices;
            try
            {
                gstInvoices = _db.Set<InvoiceDropdownVM>()
                                 .FromSqlRaw(@"
                                     SELECT 
                                         TRY_CONVERT(int, Inv_Id) AS Id,
                                         CAST([Invoice_No] as varchar(50)) + '(' + ISNULL([Customer Name],'') + ')' + CAST([Invoice Date] as varchar(50)) AS Name
                                     FROM View_Select_Gst_Invoice
                                     WHERE ISNULL(usertype,'') = '1'
                                     ORDER BY TRY_CONVERT(int, Inv_Id)
                                 ")
                                 .AsEnumerable()
                                 .ToList();
            }
            catch
            {
                gstInvoices = _db.Set<InvoiceDropdownVM>()
                                 .FromSqlRaw(@"
                                     SELECT 
                                         TRY_CONVERT(int, inv.Inv_Id) AS Id,
                                         CAST(inv.Inv_Id AS varchar(50)) + '(' + ISNULL(c.Name,'') + ')' + ISNULL(CONVERT(varchar(10), inv.Inv_Date, 120),'') AS Name
                                     FROM tbl_Invoice_mst inv
                                     INNER JOIN tbl_Order_mst o ON o.Order_Id = inv.Order_Id
                                     LEFT JOIN tbl_customer_mst c ON TRY_CONVERT(int, o.Customer_Id) = c.CustomerId
                                     WHERE (
                                             ISNULL(UPPER(LTRIM(RTRIM(inv.Gst_Type))),'') = 'GST'
                                          OR TRY_CONVERT(decimal(18,4), inv.Inv_Gst_per) > 0
                                          OR TRY_CONVERT(decimal(18,4), inv.Inv_IGst_per) > 0
                                     )
                                       AND ISNULL(UPPER(LTRIM(RTRIM(inv.Inv_Delete_Status))),'NO') <> 'YES'
                                       AND ISNULL(c.UserType,'') = '1'
                                     ORDER BY TRY_CONVERT(int, inv.Inv_Id)
                                 ")
                                 .AsEnumerable()
                                 .ToList();
            }

            List<InvoiceDropdownVM> estimateInvoices;
            try
            {
                estimateInvoices = _db.Set<InvoiceDropdownVM>()
                                      .FromSqlRaw(@"
                                          SELECT 
                                              TRY_CONVERT(int, Inv_Id) AS Id,
                                              CAST([Invoice_No] as varchar(50)) + '(' + ISNULL([Customer Name],'') + ')' + CAST([Invoice Date] as varchar(50)) AS Name
                                          FROM View_Select_Estimate_Invoice
                                          WHERE ISNULL(usertype,'') = '1'
                                          ORDER BY TRY_CONVERT(int, Inv_Id)
                                      ")
                                      .AsEnumerable()
                                      .ToList();
            }
            catch
            {
                estimateInvoices = _db.Set<InvoiceDropdownVM>()
                                      .FromSqlRaw(@"
                                          SELECT 
                                              TRY_CONVERT(int, inv.Inv_Id) AS Id,
                                              CAST(inv.Inv_Id AS varchar(50)) + '(' + ISNULL(c.Name,'') + ')' + ISNULL(CONVERT(varchar(10), inv.Inv_Date, 120),'') AS Name
                                          FROM tbl_Invoice_mst inv
                                          INNER JOIN tbl_Order_mst o ON o.Order_Id = inv.Order_Id
                                          LEFT JOIN tbl_customer_mst c ON TRY_CONVERT(int, o.Customer_Id) = c.CustomerId
                                          WHERE NOT (
                                             ISNULL(UPPER(LTRIM(RTRIM(inv.Gst_Type))),'') = 'GST'
                                             OR TRY_CONVERT(decimal(18,4), inv.Inv_Gst_per) > 0
                                             OR TRY_CONVERT(decimal(18,4), inv.Inv_IGst_per) > 0
                                          )
                                            AND ISNULL(UPPER(LTRIM(RTRIM(inv.Inv_Delete_Status))),'NO') <> 'YES'
                                            AND ISNULL(c.UserType,'') = '1'
                                          ORDER BY TRY_CONVERT(int, inv.Inv_Id)
                                      ")
                                      .AsEnumerable()
                                      .ToList();
            }

            return View("Patient", new InvoiceViewModel
            {
                InvoiceDate = DateTime.Today,
                OrderDropdowns = orders,
                InvoiceList1 = gstInvoices,
                InvoiceList2 = estimateInvoices
            });
        }


        // ================= GET ORDER DETAILS =================
        [HttpGet]
        public JsonResult GetOrderDetails(int orderId)
        {
            try
            {
                _logger.LogInformation("GetOrderDetails called with orderId={OrderId}", orderId);
                Console.WriteLine($"[InvoiceController] GetOrderDetails orderId={orderId}");

                var order = _db.OrderMasters.FirstOrDefault(o => o.Order_Id == orderId);

                if (order == null)
                {
                    _logger.LogWarning("GetOrderDetails: order not found for orderId={OrderId}", orderId);
                    Console.WriteLine($"[InvoiceController] GetOrderDetails: order not found for orderId={orderId}");
                    return Json(new { success = false, message = "Order not found" });
                }

                var items = _db.Set<ItemDetailDto>()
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

                decimal subtotalExTax = 0m;
                decimal totalWithTax = 0m;

                foreach (var item in items)
                {
                    decimal sgst = item.GstPer / 2m;
                    decimal cgst = item.GstPer / 2m;

                    decimal sgstVal = item.Price * sgst / 100m;
                    decimal cgstVal = item.Price * cgst / 100m;
                    decimal igstVal = item.Price * item.IgstPer / 100m;

                    decimal unitTotal = item.Price + sgstVal + cgstVal + igstVal;

                    subtotalExTax += item.Price * item.Quantity;
                    totalWithTax += unitTotal * item.Quantity;
                }

                var discountVal = order.Order_Discount_Amt ?? 0m;
                var shippingVal = order.Shipping_Charges ?? 0m;

                _logger.LogInformation(
                    "GetOrderDetails: orderId={OrderId}, customerId={CustomerId}, discount={Discount}, shipping={Shipping}, subtotalExTax={SubtotalExTax}, totalWithTax={TotalWithTax}",
                    orderId, order.Customer_Id, discountVal, shippingVal, subtotalExTax, totalWithTax);
                Console.WriteLine($"[InvoiceController] GetOrderDetails result orderId={orderId}, customerId={order.Customer_Id}, discount={discountVal}, shipping={shippingVal}, subtotalExTax={subtotalExTax}, totalWithTax={totalWithTax}");

                return Json(new
                {
                    success = true,
                    customerId = order.Customer_Id?.ToString() ?? "",
                    discount = discountVal,
                    shipping = shippingVal,
                    gstType = order.Gst_Type ?? "Non Gst",
                    subtotalExTax,
                    totalWithTax,
                    items
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetOrderDetails for orderId={OrderId}", orderId);
                Console.WriteLine($"[InvoiceController] GetOrderDetails exception for orderId={orderId}: {ex}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ================= SAVE INVOICE =================
        [HttpPost]
        public IActionResult SaveInvoice(InvoiceViewModel model)
        {
            using var txn = _db.Database.BeginTransaction();

            try
            {
                _logger.LogInformation(
                    "SaveInvoice called with OrderId={OrderId}, CustomerId={CustomerId}, model.ShippingCharge={ShippingCharge}, model.DiscountAmount={DiscountAmount}",
                    model.OrderId, model.CustomerId, model.ShippingCharge, model.DiscountAmount);
                Console.WriteLine($"[InvoiceController] SaveInvoice OrderId={model.OrderId}, CustomerId={model.CustomerId}, model.ShippingCharge={model.ShippingCharge}, model.DiscountAmount={model.DiscountAmount}");

                var order = _db.OrderMasters.FirstOrDefault(o => o.Order_Id == model.OrderId);
                if (order == null)
                {
                    _logger.LogWarning("SaveInvoice: order not found for OrderId={OrderId}", model.OrderId);
                    Console.WriteLine($"[InvoiceController] SaveInvoice: order not found for OrderId={model.OrderId}");
                    return Json(new { success = false, message = "Order not found" });
                }

                var orderShipping = order.Shipping_Charges ?? 0m;
                var orderDiscount = order.Order_Discount_Amt ?? 0m;

                _logger.LogInformation(
                    "SaveInvoice will use order values: orderId={OrderId}, order.Shipping_Charges={Shipping}, order.Order_Discount_Amt={Discount}",
                    model.OrderId, orderShipping, orderDiscount);
                Console.WriteLine($"[InvoiceController] SaveInvoice using order values: OrderId={model.OrderId}, Shipping_Charges={orderShipping}, Order_Discount_Amt={orderDiscount}");

                var invoice = new InvoiceMaster
                {
                    Inv_Date = model.InvoiceDate,
                    Inv_Creation_Date = DateTime.Now,

                    Customer_Id = model.CustomerId ?? "",
                    Order_Id = model.OrderId,

                    Created_By = "Admin",
                    Inv_Delete_Status = "No",
                    Inv_Approve_Status = "Pending",

                    Shipping_Charge = orderShipping,
                    Inv_Gst_per = model.Inv_Gst_per,
                    Inv_IGst_per = model.Inv_IGst_per,
                    Gst_Type = model.GstType ?? "NA",
                    Inv_Discount_Amt = orderDiscount,
                    Payment_Status = model.PaymentStatus ?? "Pending",
                    Return_Status = "No",
                    Status_Update_Date = DateTime.Now
                };

                _db.InvoiceMasters.Add(invoice);
                _db.SaveChanges();

                var orderItems = _db.Set<ItemDetailDto>()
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
                    ", model.OrderId)
                    .AsEnumerable()
                    .ToList();

                foreach (var item in orderItems)
                {
                    _db.InvoiceDetails.Add(new InvoiceDetails
                    {
                        Inv_Id = invoice.Inv_Id,
                        Inv_Detail_Date = DateTime.Now,
                        Item_Id = item.ItemId,
                        Item_Quantity = (int)Math.Round(item.Quantity),
                        Item_Price = item.Price,
                        Item_Prescription = item.Prescription ?? "NA",
                        Item_Gst_Per = item.GstPer,
                        Item_Igst_Per = item.IgstPer
                    });
                }



                _db.SaveChanges();
                txn.Commit();

                _logger.LogInformation(
                    "SaveInvoice completed: Inv_Id={InvId}, OrderId={OrderId}, Shipping_Charge={Shipping}, Inv_Discount_Amt={Discount}",
                    invoice.Inv_Id, invoice.Order_Id, invoice.Shipping_Charge, invoice.Inv_Discount_Amt);
                Console.WriteLine($"[InvoiceController] SaveInvoice completed: Inv_Id={invoice.Inv_Id}, OrderId={invoice.Order_Id}, Shipping_Charge={invoice.Shipping_Charge}, Inv_Discount_Amt={invoice.Inv_Discount_Amt}");

                return Json(new { success = true, message = "Invoice created successfully!" });
            }
            catch (Exception ex)
            {
                txn.Rollback();
                _logger.LogError(ex, "Error in SaveInvoice for OrderId={OrderId}", model.OrderId);
                Console.WriteLine($"[InvoiceController] SaveInvoice exception for OrderId={model.OrderId}: {ex}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ================= PRINT INVOICE =================
        public IActionResult Print(int id)
        {
            var invRow = _db.Set<InvoiceMasterPrintDto>()
                            .FromSqlRaw(@"
                                SELECT 
                                    ISNULL(TRY_CONVERT(int, Inv_Id), 0) AS Inv_Id,
                                    ISNULL(Inv_Date, GETDATE()) AS Inv_Date,
                                    ISNULL(TRY_CONVERT(varchar(50), Customer_Id), '') AS Customer_Id,
                                    ISNULL(TRY_CONVERT(int, Order_Id), 0) AS Order_Id,
                                    ISNULL(TRY_CONVERT(decimal(18,4), Shipping_Charge), 0) AS Shipping_Charge,
                                    ISNULL(TRY_CONVERT(decimal(18,4), Inv_Discount_Amt), 0) AS Inv_Discount_Amt,
                                    ISNULL(Gst_Type, 'NA') AS Gst_Type,
                                    ISNULL(Payment_Status, 'Pending') AS Payment_Status
                                FROM tbl_Invoice_mst
                                WHERE TRY_CONVERT(int, Inv_Id) = {0}
                            ", id)
                            .AsEnumerable()
                            .FirstOrDefault();
            if (invRow == null)
            {
                _logger.LogWarning("Print: invoice not found for Inv_Id={InvId}", id);
                Console.WriteLine($"[InvoiceController] Print: invoice not found for Inv_Id={id}");
                return NotFound();
            }

            _logger.LogInformation(
                "Print: loaded invoice Inv_Id={InvId}, Order_Id={OrderId}, Shipping_Charge={Shipping}, Inv_Discount_Amt={Discount}, Gst_Type={GstType}, Payment_Status={PaymentStatus}",
                invRow.Inv_Id, invRow.Order_Id, invRow.Shipping_Charge, invRow.Inv_Discount_Amt, invRow.Gst_Type, invRow.Payment_Status);
            Console.WriteLine($"[InvoiceController] Print: Inv_Id={invRow.Inv_Id}, Order_Id={invRow.Order_Id}, Shipping_Charge={invRow.Shipping_Charge}, Inv_Discount_Amt={invRow.Inv_Discount_Amt}, Gst_Type={invRow.Gst_Type}, Payment_Status={invRow.Payment_Status}");

            OrderMaster order = null;
            if (invRow.Order_Id > 0)
            {
                order = _db.OrderMasters.FirstOrDefault(x => x.Order_Id == invRow.Order_Id);
            }

            PatientMaster customer = null;
            if (int.TryParse(invRow.Customer_Id, out int customerId))
            {
                customer = _db.PatientMasters.FirstOrDefault(x => x.CustomerId == customerId);
            }

            if (customer == null && order != null && order.Customer_Id.HasValue)
            {
                customer = _db.PatientMasters.FirstOrDefault(x => x.CustomerId == order.Customer_Id.Value);
            }

            if (order != null)
            {
                _logger.LogInformation(
                    "Print: related order loaded Order_Id={OrderId}, Order_Discount_Amt={OrderDiscount}, Shipping_Charges={OrderShipping}",
                    order.Order_Id, order.Order_Discount_Amt, order.Shipping_Charges);
                Console.WriteLine($"[InvoiceController] Print: related order Order_Id={order.Order_Id}, Order_Discount_Amt={order.Order_Discount_Amt}, Shipping_Charges={order.Shipping_Charges}");
            }

            var invDetails = _db.Set<InvoiceDetailPrintDto>()
                                .FromSqlRaw(@"
                                    SELECT 
                                        ISNULL(TRY_CONVERT(int, Item_Id), 0) AS Item_Id,
                                        ISNULL(TRY_CONVERT(decimal(18,4), Item_Quantity), 0) AS Item_Quantity,
                                        ISNULL(TRY_CONVERT(decimal(18,4), Item_Price), 0) AS Item_Price,
                                        ISNULL(Item_Prescription, '') AS Item_Prescription,
                                        ISNULL(TRY_CONVERT(decimal(18,4), Item_Gst_Per), 0) AS Item_Gst_Per,
                                        ISNULL(TRY_CONVERT(decimal(18,4), Item_Igst_Per), 0) AS Item_Igst_Per
                                    FROM tbl_Invoice_details
                                    WHERE TRY_CONVERT(int, Inv_Id) = {0}
                                ", id)
                                .AsEnumerable()
                                .ToList();

            var items = new List<InvoicePrintItemVM>();
            int srNo = 1;
            decimal totalTax = 0;
            decimal totalBasic = 0;

            foreach (var item in invDetails)
            {
                var itemMaster = _db.ItemMasters.FirstOrDefault(x => x.Item_Id == item.Item_Id);
                
                decimal qty = item.Item_Quantity;
                decimal price = item.Item_Price; // Unit Price
                decimal basic = qty * price;

                decimal gstPer = item.Item_Gst_Per;
                decimal igstPer = item.Item_Igst_Per;

                decimal sgstPer = gstPer / 2;
                decimal cgstPer = gstPer / 2;
                
                // Tax Calculation on Basic Amount (Qty * Price)
                decimal sgstVal = (basic * sgstPer) / 100;
                decimal cgstVal = (basic * cgstPer) / 100;
                decimal igstVal = (basic * igstPer) / 100;

                decimal itemTotal = basic + sgstVal + cgstVal + igstVal;

                totalBasic += basic;
                totalTax += (sgstVal + cgstVal + igstVal);

                items.Add(new InvoicePrintItemVM
                {
                    SrNo = srNo++,
                    ItemName = itemMaster?.Item_Name ?? "Unknown",
                    Prescription = item.Item_Prescription,
                    Quantity = (int)qty,
                    UnitPrice = price,
                    TotalBasic = basic,
                    SGSTPer = sgstPer,
                    SGSTVal = sgstVal,
                    CGSTPer = cgstPer,
                    CGSTVal = cgstVal,
                    IGSTPer = igstPer,
                    IGSTVal = igstVal,
                    TotalAmount = itemTotal
                });
            }

            // FIX: If Invoice has 0 shipping/discount, try to pull from Order (for legacy/buggy records)
            decimal finalShipping = invRow.Shipping_Charge;
            decimal finalDiscount = invRow.Inv_Discount_Amt;

            if (finalShipping == 0 && order != null && (order.Shipping_Charges ?? 0) > 0)
            {
                finalShipping = order.Shipping_Charges.Value;
                _logger.LogInformation("Print: Used fallback Order Shipping: {Shipping}", finalShipping);
            }
            if (finalDiscount == 0 && order != null && (order.Order_Discount_Amt ?? 0) > 0)
            {
                finalDiscount = order.Order_Discount_Amt.Value;
                _logger.LogInformation("Print: Used fallback Order Discount: {Discount}", finalDiscount);
            }

            // Calculate Grand Total
            decimal grandTotal = totalBasic + totalTax + finalShipping - finalDiscount;

            // Fetch State Name
            string customerStateName = customer?.State ?? "";
            if (!string.IsNullOrEmpty(customer?.State))
            {
                // Fix for "The data types text and nvarchar are incompatible in the equal to operator"
                // Cast state_code to varchar/nvarchar explicitly in the query or use AsEnumerable (client-side eval) 
                // if the column type in DB is actually TEXT (which is deprecated but might be the case here).
                // Or try simple string comparison if EF Core can handle it.
                // Since user reported SQL error, we'll try a raw SQL or simple Contains/Like if strict equality fails on TEXT type.
                
                // However, TEXT type cannot be compared with =. It must be converted.
                // Let's try loading all states into memory first (small table) then filter.
                var allStates = _db.AllStates.ToList(); 
                var stateObj = allStates.FirstOrDefault(s => s.state_code == customer.State);
                
                if (stateObj != null)
                {
                    customerStateName = stateObj.state_name;
                }
            }

            var vm = new InvoicePrintVM
            {
                InvoiceId = id,
                InvoiceNo = "INV-" + id.ToString("D4"),
                InvoiceDate = invRow.Inv_Date,
                
                CustomerName = customer?.Name ?? "Unknown",
                CustomerAddress = customer?.Address ?? "",
                CustomerState = customerStateName,
                CustomerMobile = customer?.Phone ?? "",
                CustomerGST = customer?.GSTNo ?? "",
                
                TotalBeforeTax = totalBasic,
                TotalTax = totalTax,
                ShippingCharge = finalShipping,
                Discount = finalDiscount,
                GrandTotal = grandTotal,
                AmountInWords = ConvertNumbertoWords((long)grandTotal),
                
                PaymentStatus = invRow.Payment_Status,
                PaymentMode = order?.PaymentStatus ?? invRow.Payment_Status,
                Remark = order?.Remark ?? "", 
                GstType = invRow.Gst_Type,
                Items = items
            };

            return View(vm);
        }

        private string ConvertNumbertoWords(long number)
        {
            if (number == 0) return "ZERO";
            if (number < 0) return "minus " + ConvertNumbertoWords(Math.Abs(number));
            string words = "";
            if ((number / 10000000) > 0)
            {
                words += ConvertNumbertoWords(number / 10000000) + " CRORE ";
                number %= 10000000;
            }
            if ((number / 100000) > 0)
            {
                words += ConvertNumbertoWords(number / 100000) + " LAKH ";
                number %= 100000;
            }
            if ((number / 1000) > 0)
            {
                words += ConvertNumbertoWords(number / 1000) + " THOUSAND ";
                number %= 1000;
            }
            if ((number / 100) > 0)
            {
                words += ConvertNumbertoWords(number / 100) + " HUNDRED ";
                number %= 100;
            }
            if (number > 0)
            {
                if (words != "") words += "AND ";
                var unitsMap = new[] { "ZERO", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN" };
                var tensMap = new[] { "ZERO", "TEN", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY" };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += " " + unitsMap[number % 10];
                }
            }
            return words;
        }
    }
}
