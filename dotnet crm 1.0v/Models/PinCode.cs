// PinCode.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_smrs_web_app.Models
{
    [Table("Pin$")]
    public class PinCode
    {
        [Key]
        [Column("pincode")]
        public double Pincode { get; set; }
        
        [Column("officename")] // This should match your actual database column name
        public string? OfficeName { get; set; }
    }
}