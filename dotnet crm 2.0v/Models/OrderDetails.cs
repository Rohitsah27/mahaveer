using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_smrs_web_app.Models
{
    public class OrderDetails
    {
        [Key]
        public int Order_Details_Id { get; set; }

        public int? Order_Id { get; set; }
        public DateTime? Order_details_Date { get; set; }
        public int? Item_Id { get; set; }
        public decimal? Item_Quantity { get; set; }
        public decimal? Item_Price { get; set; }
        public string? Item_Prescription { get; set; }
        public decimal? Item_Gst_Per { get; set; }
        public decimal? Item_Igst_Per { get; set; }

        public decimal? ptr { get; set; }
        public decimal? cdper { get; set; }
        public decimal? srate { get; set; }
        public decimal? value { get; set; }
        public decimal? tdper { get; set; }
        public decimal? salesvalue { get; set; }

        // Navigation properties
        [ForeignKey("Order_Id")]
        public virtual OrderMaster? Order { get; set; }

        [ForeignKey("Item_Id")]
        public virtual ItemMaster? Item { get; set; }
    }
}