// AllState.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_smrs_web_app.Models
{
    [Table("all_states")] // Make sure table name matches exactly
    public class AllState
    {
        [Key]
        [Column("state_code")]
        public string? state_code { get; set; }
        
        [Column("state_name")]
        public string? state_name { get; set; }
        
        [Column("country_code")]
        public string? country_code { get; set; }
    }
}