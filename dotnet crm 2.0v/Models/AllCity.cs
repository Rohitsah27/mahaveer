// AllCity.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_smrs_web_app.Models
{
    [Table("all_cities")] // Make sure table name matches exactly
    public class AllCity
    {
        [Key]
        [Column("city_code")]
        public string? city_code { get; set; }
        
        [Column("city_name")]
        public string? city_name { get; set; }
        
        [Column("state_code")]
        public string? state_code { get; set; }
    }
}