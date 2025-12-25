using System.ComponentModel.DataAnnotations;

namespace Excell_On_Services.Models
{
    public class Client
    {
        [Key]
        public int ClientId { get; set; }

        [Required]
        public string ClientName { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string ContactPerson { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string TypeOfBusiness { get; set; }

        
        public string Status { get; set; } = "Pending";

        
        public string? UserEmail { get; set; }
    }
}