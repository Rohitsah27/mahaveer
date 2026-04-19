namespace dotnet_smrs_web_app.Models
{
    public class CustomerOrderViewModel
    {
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }

        public string? Address { get; set; }
        public string? Phone { get; set; }

        public decimal ShippingCharge { get; set; }
        public decimal DiscountAmount { get; set; }

        public string? Remark { get; set; }
        public string? PaymentMode { get; set; }
        public string? GstType { get; set; }

        // ✅ FROM FORM
        public string? ItemsJson { get; set; }

        // ✅ PARSED LIST
        public List<OrderItemVM> Items =>
            string.IsNullOrEmpty(ItemsJson)
                ? new List<OrderItemVM>()
                : System.Text.Json.JsonSerializer
                    .Deserialize<List<OrderItemVM>>(ItemsJson)!;

        public List<PatientMaster>? Customers { get; set; }
        public List<OrderDropdownVM>? OrderDropdowns { get; set; }
    }

    public class OrderItemVM
    {
        public int Item_Id { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
