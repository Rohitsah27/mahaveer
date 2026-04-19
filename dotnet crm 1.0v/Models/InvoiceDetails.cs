using System;
using System.ComponentModel.DataAnnotations;

namespace dotnet_smrs_web_app.Models
{
    public class InvoiceDetails
    {
        [Key]
        public int Inv_Detail_Id { get; set; }
        public int Inv_Id { get; set; }
        public DateTime Inv_Detail_Date { get; set; }

        public int Item_Id { get; set; }
        public int Item_Quantity { get; set; }
        public decimal Item_Price { get; set; }

        public string? Item_Prescription { get; set; }
        public decimal Item_Gst_Per { get; set; }
        public decimal Item_Igst_Per { get; set; }
    }
}
