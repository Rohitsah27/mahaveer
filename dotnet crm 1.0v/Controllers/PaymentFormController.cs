using dotnet_smrs_web_app.Data;
using dotnet_smrs_web_app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;

namespace dotnet_smrs_web_app.Controllers
{
    public class PaymentFormController : Controller
    {
        private readonly AppDbContext _db;

        public PaymentFormController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetCustomers(string userType)
        {
            try
            {
                var type = string.IsNullOrWhiteSpace(userType) ? null : userType;
                var query = _db.PatientMasters.AsQueryable();
                if (!string.IsNullOrEmpty(type))
                {
                    query = query.Where(c => c.UserType == type && c.Status == "Active");
                }
                var items = query.Select(c => new
                {
                    id = c.CustomerId,
                    text = (c.Name ?? "") + "(" + (c.Phone ?? "") + ")"
                }).ToList();
                return Json(new { success = true, items });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetOrders(int customerId, bool onlyPending = true)
        {
            try
            {
                var q = _db.OrderMasters.Where(o => o.Customer_Id == customerId && o.Order_Delete_Status != "Yes");
                if (onlyPending)
                {
                    q = q.Where(o => o.Payment_status == "Pending");
                }
                var items = q.Select(o => new { id = o.Order_Id, text = o.Order_Id.ToString() }).ToList();
                return Json(new { success = true, items });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetAccounts()
        {
            try
            {
                var accounts = _db.Set<BankAccountDto>()
                    .FromSqlRaw(@"
                        SELECT B_Id, Account_No + '(' + B_name + ')' AS AccountNo
                        FROM tbl_Bank_mst
                    ")
                    .AsEnumerable()
                    .Select(a => new { id = a.B_Id, text = a.AccountNo })
                    .ToList();
                return Json(new { success = true, items = accounts });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetAmount(int orderId)
        {
            try
            {
                var order = _db.OrderMasters.FirstOrDefault(o => o.Order_Id == orderId);
                if (order == null) return Json(new { success = false, message = "Order not found" });

                // Calculate Total Amount using Raw SQL matching PatientOrder logic (Sum(Price*Qty) + Shipping - Discount)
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
                decimal total = totalRes?.Amount ?? 0m;

                // Use parameterized query to prevent SQL injection and handle nulls
                var alreadyReceivedQuery = _db.Set<AmountDto>()
                    .FromSqlRaw(@"
                        SELECT ISNULL(SUM(pamount),0) AS Amount
                        FROM tbl_paymentDetails
                        WHERE invoiceid = {0} AND isdelete = 'No'
                    ", orderId.ToString()); // Explicitly convert to string if invoiceid is varchar
                    
                var received = alreadyReceivedQuery.AsEnumerable().FirstOrDefault();
                var alreadyReceived = received?.Amount ?? 0m;

                var pending = total - alreadyReceived;
                if (pending < 0) pending = 0;

                return Json(new { success = true, total, alreadyReceived, pending });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult Submit([FromBody] PaymentSubmitDto payload)
        {
            try
            {
                if (payload == null) return Json(new { success = false, message = "Invalid payload" });
                if (payload.CustomerId <= 0 || payload.OrderId <= 0 || payload.Amount <= 0)
                    return Json(new { success = false, message = "Missing required fields" });

                // Use SqlParameters to handle DBNull correctly
                var pInvoiceId = new SqlParameter("@invoiceid", payload.OrderId);
                var pAmount = new SqlParameter("@pamount", payload.Amount);
                var pUserId = new SqlParameter("@userid", DBNull.Value); // userid is explicitly null in original code
                var pCustomerId = new SqlParameter("@customerid", payload.CustomerId);
                
                var pBankId = new SqlParameter("@BankId", SqlDbType.Int);
                pBankId.Value = (payload.PaymentMode == "cheque" || payload.PaymentMode == "Bank Transfer") && payload.BankId.HasValue 
                    ? payload.BankId.Value : DBNull.Value;

                var pAccountNo = new SqlParameter("@AccountNo", SqlDbType.VarChar);
                pAccountNo.Value = (payload.PaymentMode == "cheque" || payload.PaymentMode == "Bank Transfer") && !string.IsNullOrWhiteSpace(payload.AccountNo)
                    ? payload.AccountNo : DBNull.Value;

                var pPaymentMode = new SqlParameter("@PaymentMode", SqlDbType.VarChar);
                pPaymentMode.Value = payload.PaymentMode ?? (object)DBNull.Value;

                var pChequeDate = new SqlParameter("@ChequeDate", SqlDbType.VarChar);
                pChequeDate.Value = !string.IsNullOrWhiteSpace(payload.ChequeDate) ? payload.ChequeDate : DBNull.Value;

                var pChequeNo = new SqlParameter("@cheque_No", SqlDbType.VarChar);
                pChequeNo.Value = !string.IsNullOrWhiteSpace(payload.ChequeNo) ? payload.ChequeNo : DBNull.Value;

                var sql = @"
                    EXEC SP_Payment_Creation 
                        @invoiceid = @invoiceid,
                        @pamount = @pamount,
                        @userid = @userid,
                        @customerid = @customerid,
                        @BankId = @BankId,
                        @AccountNo = @AccountNo,
                        @PaymentMode = @PaymentMode,
                        @ChequeDate = @ChequeDate,
                        @cheque_No = @cheque_No
                ";

                _db.Database.ExecuteSqlRaw(sql,
                    pInvoiceId,
                    pAmount,
                    pUserId,
                    pCustomerId,
                    pBankId,
                    pAccountNo,
                    pPaymentMode,
                    pChequeDate,
                    pChequeNo
                );

                return Json(new { success = true, message = "Payment Received Successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult Search(string? userType = null, int? customerId = null, int? orderId = null, string? chequeNo = null)
        {
            try
            {
                var ordString = (!orderId.HasValue || orderId == 0) ? null : orderId.Value.ToString();
                var rows = _db.Set<PaymentSearchRowDto>()
                    .FromSqlRaw(@"
                        SELECT TOP (1000)
                            p.PId,
                            p.InvoiceId,
                            ISNULL(tcm.Name,'') AS name,
                            p.PDate,
                            p.PAmount,
                            ISNULL(p.Account_No,'') AS Account_No,
                            ISNULL(p.Payment_Mode,'') AS Payment_Mode,
                            ISNULL(p.Cheque_No,'') AS Cheque_No,
                            p.ChequeDate
                        FROM tbl_PaymentDetails p
                        LEFT JOIN tbl_Customer_mst tcm
                            ON CAST(tcm.CustomerId as varchar(100)) = p.Customer_Id
                        WHERE p.Isdelete = 'No'
                          AND ( {0} IS NULL OR tcm.UserType = {0} )
                          AND ( {1} IS NULL OR tcm.CustomerId = {1} )
                          AND ( {2} IS NULL OR p.InvoiceId = {2} )
                          AND ( {3} IS NULL OR p.Cheque_No = {3} )
                        ORDER BY p.PId DESC
                    ",
                        string.IsNullOrEmpty(userType) ? null : userType,
                        (!customerId.HasValue || customerId == 0) ? null : customerId,
                        string.IsNullOrEmpty(ordString) ? null : ordString,
                        string.IsNullOrEmpty(chequeNo) ? null : chequeNo
                    )
                    .AsEnumerable()
                    .ToList();

                return Json(new { success = true, rows });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
