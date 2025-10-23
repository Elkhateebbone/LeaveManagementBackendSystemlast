using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagementSystem.Domain.Entities
{
    public class LeaveRequest
    {
        public Guid Id { get; set; }
        public string EmployeeId { get; set; }
        public IdentityUser Employee { get; set; }  // Navigation property

        public string LeaveType { get; set; } = "Annual";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public int BusinessDays { get; set; }

    }
}
