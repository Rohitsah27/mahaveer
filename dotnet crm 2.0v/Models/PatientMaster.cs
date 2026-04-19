using System.ComponentModel.DataAnnotations;

namespace dotnet_smrs_web_app.Models
{
    public class PatientMaster
    {
        [Key]
        public int CustomerId { get; set; }

        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? State { get; set; }
        public string? Pin { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? Status { get; set; }
        public string? Rating { get; set; }
        public DateTime? CreationDate { get; set; }
        public string? CreatedBy { get; set; }

        public string? UserType { get; set; }  // ALWAYS "1"

        public string? GSTNo { get; set; }
        public string? postoffice { get; set; }
        public string? village { get; set; }
        public string? AadhaarNo { get; set; }
        public string? PanNo { get; set; }
    }
}
