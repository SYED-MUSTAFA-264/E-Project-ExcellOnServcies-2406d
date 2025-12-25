namespace Excell_On_Services.Models
{
    public class employeenotification
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; } 
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; } = false;
    }
}
