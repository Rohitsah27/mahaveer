namespace dotnet_smrs_web_app.Models
{
    public class Unit
    {
        public int Unit_id { get; set; }
        public string? Unit_Name { get; set; }
        public DateTime? Unit_CreationDate { get; set; }
        public string? Unit_CreatedBy { get; set; }

        // ✅ STRING — because DB stores 'Active'
        public string? Unit_Status { get; set; }
    }
}
