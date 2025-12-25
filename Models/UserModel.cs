using System.ComponentModel.DataAnnotations;

namespace Excell_On_Services.Models
{
    public class UserModel
    {
        [Key]
        [Required]
        public int UserId { get; set; }
        [Required]
        public string UserImage { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string UserEmail { get; set; }
        [Required]
        public string UserPassword { get; set; }
        [Required]
        public string Role { get; set; } = "User";
        

    }
}
