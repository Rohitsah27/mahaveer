using Microsoft.EntityFrameworkCore;
namespace dotnet_smrs_web_app.Models
{
    public class InvoiceViewModel
    {
        public DateTime InvoiceDate { get; set; }
        public int OrderId { get; set; }
        public string CustomerId { get; set; }

        public decimal ShippingCharge { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Inv_Gst_per { get; set; }
        public decimal Inv_IGst_per { get; set; }
        public string GstType { get; set; }
        public string PaymentStatus { get; set; }

        public List<OrderDetails>? OrderItems { get; set; }
        public List<OrderMaster>? Orders { get; set; }

         public List<OrderDropdownVM>? OrderDropdowns { get; set; }

        public List<InvoiceDropdownVM>? InvoiceList1 { get; set; }
        public List<InvoiceDropdownVM>? InvoiceList2 { get; set; }
    }

    [Keyless]
    public class InvoiceDropdownVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class InvoicePrintVM
    {
        public int InvoiceId { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }

        // Receiver Details
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerState { get; set; }
        public string CustomerMobile { get; set; }
        public string CustomerGST { get; set; }

        // Sender Details (Hardcoded in View usually, but good to have)
        
        // Amounts
        public decimal TotalBeforeTax { get; set; } // Sum of (Qty * UnitPrice)
        public decimal TotalTax { get; set; }
        public decimal ShippingCharge { get; set; }
        public decimal Discount { get; set; }
        public decimal GrandTotal { get; set; }
        public string AmountInWords { get; set; }

        public string PaymentStatus { get; set; }
        public string PaymentMode { get; set; } // Maybe same as Status? Or Remark?
        public string Remark { get; set; }

        public string GstType { get; set; }

        public List<InvoicePrintItemVM> Items { get; set; } = new List<InvoicePrintItemVM>();
    }

    public class InvoicePrintItemVM
    {
        public int SrNo { get; set; }
        public string ItemName { get; set; }
        public string Prescription { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; } // Base Price
        public decimal TotalBasic { get; set; } // Qty * UnitPrice

        public decimal SGSTPer { get; set; }
        public decimal SGSTVal { get; set; }
        public decimal CGSTPer { get; set; }
        public decimal CGSTVal { get; set; }
        public decimal IGSTPer { get; set; }
        public decimal IGSTVal { get; set; }

        public decimal TotalAmount { get; set; } // Basic + Tax
    }
}
