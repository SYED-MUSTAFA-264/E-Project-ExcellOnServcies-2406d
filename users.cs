using System.ComponentModel.DataAnnotations;

namespace Excell_On_Services
{
    public class users
    {
        [Key]
        [Required]
        public int UserId { get; set; }
        [Required]
        public IFormFile UserImage { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string UserEmail { get; set; }
        [Required]
        public string UserPassword { get; set; }
        [Required]
        public string Role { get; set; } = "User";
        public string AdminCode { get; set; }
    }
}
