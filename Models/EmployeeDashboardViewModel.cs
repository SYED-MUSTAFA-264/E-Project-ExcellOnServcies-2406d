using Excell_On_Services.Models;
using System.Collections.Generic;

namespace Excell_On_Services.ViewModels
{
    public class EmployeeDashboardViewModel
    {
        
        public IEnumerable<EmployeeAssignment> Assignments { get; set; }

      
        public IEnumerable<CallLog> CallLogs { get; set; }
    }
}
