using LeaveManagementSystem.application.DTOs;
using LeaveManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Web
{
    public class LeaveQueries
    {

        private readonly ApplicationDbContext _context;

        public LeaveQueries(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<PendingLeaveDto>> GetPendingLeavesNext30DaysAsync()
        {
            var today = DateTime.UtcNow.Date;
            var next30Days = today.AddDays(30);

            var leaves = await _context.LeaveRequests
                .Where(l => l.Status == "Pending"
                            && l.StartDate >= today
                            && l.StartDate <= next30Days)
                .Include(l => l.Employee)
                .Select(l => new PendingLeaveDto
                {
                    Id = l.Id,
                    EmployeeEmail = l.Employee.Email,
                    LeaveType = l.LeaveType,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    BusinessDays = 0 // سنحسبها بعد الجلب
                })
                .ToListAsync();

            // حساب Business Days بعد جلب البيانات
            foreach (var leave in leaves)
            {
                leave.BusinessDays = GetBusinessDays(leave.StartDate, leave.EndDate);
            }

            return leaves;
        }
        private int GetBusinessDays(DateTime start, DateTime end)
        {
            int totalDays = 0;
            for (var date = start.Date; date <= end.Date; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    totalDays++;
            }
            return totalDays;
        }
    } 
}
