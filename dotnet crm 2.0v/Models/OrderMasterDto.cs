using Microsoft.EntityFrameworkCore;
using System;

namespace dotnet_smrs_web_app.Models
{
    [Keyless]
    public class OrderMasterDto
    {
        public int Order_Id { get; set; }
        public string Customer_Id { get; set; }
        public DateTime? Order_Date { get; set; }
        public decimal? Order_Discount_Amt { get; set; }
        public decimal? Shipping_Charges { get; set; }
        public string Gst_Type { get; set; }
        public string? PaymentStatus { get; set; }
        
    }
}
