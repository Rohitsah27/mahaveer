using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_smrs_web_app.Models
{
    public class OrderMaster
    {
        [Key]
        public int Order_Id { get; set; }

        public DateTime? Order_Date { get; set; }
        public int? Customer_Id { get; set; }
        public string? Order_Delete_Status { get; set; }
        public string? Order_Approve_Status { get; set; }
        public string? Customer_Type { get; set; }
        public string? Order_CreatedBy { get; set; }
        public string? Remark { get; set; }
        public string? PaymentStatus { get; set; }
        public decimal? Order_Discount_Amt { get; set; }
        public DateTime? Order_Creation_Date { get; set; }
        public decimal? Shipping_Charges { get; set; }
        public string? Gst_Type { get; set; }
        public string? Payment_status { get; set; }
        public string? return_Status { get; set; }
        public DateTime? Status_Update_Date { get; set; }
        public string? return_remark { get; set; }
        public string? CancelStatus { get; set; }
        public string? CancelReason { get; set; }

        // Navigation properties
        [ForeignKey("Customer_Id")]
        public virtual PatientMaster? Customer { get; set; }

        public virtual ICollection<OrderDetails>? OrderDetails { get; set; }
    }
}