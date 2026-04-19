namespace dotnet_smrs_web_app.Models
{
    public class Category
    {
        public int Cat_Id { get; set; }
        public string? Cat_Name { get; set; }
        public DateTime? Creation_Date { get; set; }
        public string? Created_By { get; set; }
        public string? Status { get; set; }   // Active / Inactive
    }
}
