namespace Excell_On_Services.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public int? UserId { get; set; }
        public int DepartmentId { get; set; }
        public int ServiceId { get; set; }
        public string Designation { get; set; }
        public decimal Salary { get; set; }
        public DateTime JoiningDate { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }

        public UserModel User { get; set; }
        public Departments Department { get; set; }
        public ServiceModel Service { get; set; }
      
        public ICollection<EmployeeAssignment> EmployeeAssignments { get; set; }

    }
}
