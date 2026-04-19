namespace dotnet_smrs_web_app.Models
{
    public class DispatchedDetails
    {
        public int D_Id { get; set; }

        public string Order_Id { get; set; }   // ✅ FIXED

        public DateTime D_Date { get; set; }
        public DateTime Creation_Date { get; set; }

        public string? Send_By { get; set; }
        public string? Sender_Name { get; set; }
        public string? consignment_No { get; set; }
        public string? Sender_Url { get; set; }
        public string? Remark { get; set; }

        public string? Created_by { get; set; }
    }
}
