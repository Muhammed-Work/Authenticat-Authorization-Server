using System.ComponentModel.DataAnnotations;

namespace AuthenticatServer.Models
{
    public class LoginModel
    {
        [Required]
        [StringLength(256)]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

}
