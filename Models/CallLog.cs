using System.ComponentModel.DataAnnotations;

namespace Excell_On_Services.Models
{
    public class CallLog
    {
        [Key]
        public int CallLogId { get; set; }

       
        public int ClientId { get; set; }

        public string CustomerName { get; set; }

        public string CustomerPhone { get; set; }

        public string IssueDescription { get; set; }

     
        public string ServiceType { get; set; }

       
        public int? EmployeeId { get; set; }

        public DateTime CallDateTime { get; set; }

       
        public int CallDuration { get; set; }

       
        public string Status { get; set; }


        public Client Client { get; set; }
        public Employee Employee { get; set; }
    }
}
