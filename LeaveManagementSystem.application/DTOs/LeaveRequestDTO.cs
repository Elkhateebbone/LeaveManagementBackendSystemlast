using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagementSystem.application.DTOs
{
    public class LeaveRequestDTO
    {
        public Guid Id { get; set; }
        public string EmployeeEmail { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int BusinessDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
