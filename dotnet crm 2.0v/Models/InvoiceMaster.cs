using System;
using System.ComponentModel.DataAnnotations;

namespace dotnet_smrs_web_app.Models
{
    public class InvoiceMaster
    {
        [Key]
        public int Inv_Id { get; set; }
        public DateTime Inv_Date { get; set; }
        public DateTime Inv_Creation_Date { get; set; }

        public string? Customer_Id { get; set; }
        public int Order_Id { get; set; }

        public string? Created_By { get; set; }
        public DateTime? Modify_date { get; set; }

        public string? Inv_Delete_Status { get; set; }
        public string? Inv_Approve_Status { get; set; }

        public decimal Shipping_Charge { get; set; }
        public decimal Inv_Gst_per { get; set; }
        public decimal Inv_IGst_per { get; set; }

        public string? Gst_Type { get; set; }
        public decimal Inv_Discount_Amt { get; set; }

        public string? Payment_Status { get; set; }
        public string? Return_Status { get; set; }
        public DateTime? Status_Update_Date { get; set; }
    }
}
