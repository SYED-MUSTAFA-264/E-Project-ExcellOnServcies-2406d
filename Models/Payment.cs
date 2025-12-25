using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Excell_On_Services.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int ClientId { get; set; }
        [ForeignKey("ClientId")]
        public Client Client { get; set; }

        [Required]
        public int ClientServiceId { get; set; }
        [ForeignKey("ClientServiceId")]
        public ClientService ClientService { get; set; }

        [Required]
        public int EmployeesUsed { get; set; }

        [Required]
        public int TotalDays { get; set; }

        [Required]
        public decimal RatePerDay { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

