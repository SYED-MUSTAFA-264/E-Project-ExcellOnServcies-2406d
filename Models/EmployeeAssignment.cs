using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excell_On_Services.Models
{
    public class EmployeeAssignment
    {
        [Key]
        public int AssignmentId { get; set; }

 
        [Required]
        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }

   
        [Required]
        public int ClientId { get; set; }
        [ForeignKey("ClientId")]
        public Client Client { get; set; }

        
        [Required]
        public int ClientServiceId { get; set; }
        [ForeignKey("ClientServiceId")]
        public ClientService ClientService { get; set; }

    
        public DateTime AssignedAt { get; set; } = DateTime.Now;

     
        [Required]
        public string Status { get; set; } = "Assigned"; 
    }
}
