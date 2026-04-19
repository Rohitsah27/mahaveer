using Microsoft.EntityFrameworkCore;

namespace dotnet_smrs_web_app.Models
{
    [Keyless]
    public class ItemDetailDto
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string Prescription { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal GstPer { get; set; }
        public decimal IgstPer { get; set; }
    }
}
