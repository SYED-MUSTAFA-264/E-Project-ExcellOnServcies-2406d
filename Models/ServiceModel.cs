using System.ComponentModel.DataAnnotations;

namespace Excell_On_Services.Models
{
    public class ServiceModel
    {
        [Key]
        public int ServiceId { get; set; }                
        [Required]
        public string ServiceName { get; set; }           

        [Required]
        public string Description { get; set; }           

        [Required]
        public decimal ServicePrice { get; set; }         

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;  

        public DateTime? UpdatedAt { get; set; }          

        public bool IsActive { get; set; } = true;       
    }
}
