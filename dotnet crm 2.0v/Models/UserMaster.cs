using System.ComponentModel.DataAnnotations;

namespace dotnet_smrs_web_app.Models
{
    public class UserMaster
    {
        [Key]
        public int UserId { get; set; }

        public string? Name { get; set; }
        public string? UserType { get; set; }
        public string? PhNo { get; set; }
        public string? UName { get; set; }
        public string? Pwd { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }

        // IMPORTANT: Make nullable to avoid SQL NULL errors
       public string? IsDelete { get; set; }
    }
}
