using System;

namespace dotnet_smrs_web_app.Models
{
    // ViewModel for Order Report
    public class OrderReportViewModel
{
    public OrderMaster Order { get; set; } = null!;
    public PatientMaster Customer { get; set; } = null!;
    public decimal Gst_Type { get; set; } 
    public decimal Amount { get; set; } 
    public decimal Paidamount { get; set; } 
    public decimal RemainingAmt { get; set; } 
    public decimal ConsignmentNo1 { get; set; } 
    public string PaymentStatus { get; set; } = string.Empty;
    public string CancelStatus { get; set; } = string.Empty;
    public string CancelReason { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public string ConsignmentNo { get; set; } = string.Empty;
}

    public class CustomerDropdownViewModel
    {
        public int CustomerId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? UserType { get; set; }
    }

    public class SelectListItem
    {
        public string? Value { get; set; }
        public string? Text { get; set; }
    }
}