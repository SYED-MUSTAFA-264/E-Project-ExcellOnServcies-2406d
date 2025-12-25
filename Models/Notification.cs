using System.ComponentModel.DataAnnotations;

namespace Excell_On_Services.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Message { get; set; }

        
        public string IconClass { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string TargetRole { get; set; } 
        public int? TargetUserId { get; set; } 
    }
}
