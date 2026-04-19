namespace dotnet_smrs_web_app.Models
{
    public class CancelOrderViewModel
    {
        public string CustomerType { get; set; }
        public int CustomerId { get; set; }
        public int OrderId { get; set; }
        public string Reason { get; set; }
    }
}
