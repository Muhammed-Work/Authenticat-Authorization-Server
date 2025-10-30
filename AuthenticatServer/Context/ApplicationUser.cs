using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AuthenticatServer.Context
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(256)]
        public override string UserName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public override string Email { get; set; }
        [Required]
        public bool IsEnable { get; set; }

        public Institution Institution { get; set; }
        public NormalUser NormalUser { get; set; }
    }
}
