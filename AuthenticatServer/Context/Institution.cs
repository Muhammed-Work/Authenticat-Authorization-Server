using System.ComponentModel.DataAnnotations;

namespace AuthenticatServer.Context
{
    public class Institution
    {
        [Key]
        public string Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public string ApplicationUserId { get; set; }

        public ApplicationUser ApplicationUser { get; set; }
    }
}
