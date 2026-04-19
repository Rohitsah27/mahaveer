using Microsoft.EntityFrameworkCore;
using System;

namespace dotnet_smrs_web_app.Models
{
    [Keyless]
    public class InvoiceMasterPrintDto
    {
        public int Inv_Id { get; set; }
        public DateTime Inv_Date { get; set; }
        public string Customer_Id { get; set; }
        public int Order_Id { get; set; }
        public decimal Shipping_Charge { get; set; }
        public decimal Inv_Discount_Amt { get; set; }
        public string Gst_Type { get; set; }
        public string Payment_Status { get; set; }
    }

    [Keyless]
    public class InvoiceDetailPrintDto
    {
        public int Item_Id { get; set; }
        public decimal Item_Quantity { get; set; }
        public decimal Item_Price { get; set; }
        public string Item_Prescription { get; set; }
        public decimal Item_Gst_Per { get; set; }
        public decimal Item_Igst_Per { get; set; }
    }
}
