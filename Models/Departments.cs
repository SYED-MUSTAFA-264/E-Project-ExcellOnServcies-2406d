using System.ComponentModel.DataAnnotations;

namespace Excell_On_Services.Models
{
    public class Departments
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; }
    }
}
