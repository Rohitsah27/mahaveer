using System.ComponentModel.DataAnnotations;

namespace dotnet_smrs_web_app.Models
{
    public class LoginViewModel
    {
        [Required]
        public string UName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Pwd { get; set; }
    }
}
