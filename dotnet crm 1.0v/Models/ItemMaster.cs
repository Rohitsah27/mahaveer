using System.ComponentModel.DataAnnotations;

namespace dotnet_smrs_web_app.Models
{
    public class ItemMaster
    {
        public int Item_Id { get; set; }

        // ✅ CHANGE THESE TO STRING
        public string? Category_Id { get; set; }
        public string? Unit_Id { get; set; }

        public string? Item_Name { get; set; }
        public string? Item_Desc { get; set; }

        public decimal Item_Price { get; set; }

        public DateTime? Item_Creation_Date { get; set; }
        public string? Item_CreatedBy { get; set; }
        public DateTime? Item_Modify_Date { get; set; }
        public string? Item_Status { get; set; }
    }

}
