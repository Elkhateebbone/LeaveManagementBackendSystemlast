using LeaveManagementSystem.application.DTOs;
using LeaveManagementSystem.Domain.Entities;
using LeaveManagementSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveRequestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly LeaveQueries _leaveQueries;

        public LeaveRequestController(ApplicationDbContext context,LeaveQueries leaveQueries)
        {
            _context = context;
            _leaveQueries = leaveQueries;
        }
        [HttpPost]
        [Route("CreateLeave")]
        [Authorize]

        public async Task<IActionResult> CreateLeave([FromBody] LeaveRequestCreateDTO dto)
        {
            var userEmail = User.Identity?.Name;
            

            var employee = await _context.Users.FirstOrDefaultAsync(e => e.Email == userEmail);
            if (employee == null)
                return Unauthorized();

            bool hasOverlap = await _context.LeaveRequests
                .AnyAsync(l => l.EmployeeId.ToString() == employee.Id &&
                               l.Status != "Rejected" &&
                               l.StartDate <= dto.EndDate &&
                               dto.StartDate <= l.EndDate);
            if (hasOverlap)
                return BadRequest("Leave request overlaps with an existing request...");


            int businessDays = 0;
            for (var day = dto.StartDate.Date; day <= dto.EndDate.Date; day = day.AddDays(1))
            {
                if (day.DayOfWeek != DayOfWeek.Saturday && day.DayOfWeek != DayOfWeek.Sunday)
                    businessDays++;
            }

            var leaveRequest = new LeaveRequest
            {
                Id = Guid.NewGuid(),
                EmployeeId =employee.Id ,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Reason = dto.Reason,
                LeaveType = dto.LeaveType,
                Status = "Pending",
                BusinessDays = businessDays
            };

            _context.LeaveRequests.Add(leaveRequest);
            await _context.SaveChangesAsync();

            return Ok(leaveRequest);
        }
        [HttpGet]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetMyLeaves()
        {
            var userEmail = User.Identity?.Name;

            var employee = await _context.Users.FirstOrDefaultAsync(e => e.Email == userEmail);
            if (employee == null)
                return Unauthorized();

            var leaves = await _context.LeaveRequests
                .Where(l => l.EmployeeId == employee.Id)
                .ToListAsync();

            return Ok(leaves);
        }
        [HttpGet]
        [Route("Pending")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetPendingLeaves()
        {
            var leaves = await _context.LeaveRequests
                .Where(l => l.Status == "Pending")
                .Include(l => l.Employee)

                .Select(l => new LeaveRequestDTO


                {
                    Id = l.Id,
                    EmployeeEmail = l.Employee.Email,
                    LeaveType = l.LeaveType,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    BusinessDays = l.BusinessDays,
                    Status = l.Status,
                    Reason = l.Reason
                })
                .ToListAsync();

            return Ok(leaves);
        }
        [HttpPatch("{id}/status")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> UpdateLeaveStatus(Guid id, [FromQuery] string status)
        {
            var leave = await _context.LeaveRequests.FindAsync(id);
            if (leave == null) return NotFound();

            if (status != "Approved" && status != "Rejected")
                return BadRequest("Status must be 'Approved' or 'Rejected'.");

            leave.Status = status;
            await _context.SaveChangesAsync();

            return Ok(leave);
        }
        [HttpGet("pending-next-30-days")]
        [Authorize(Roles = "ADMIN")]

        public async Task<IActionResult> GetPendingLeavesNext30Days()
        {
            var pendingLeaves = await _leaveQueries.GetPendingLeavesNext30DaysAsync();
            return Ok(pendingLeaves);
        }
    }
}
