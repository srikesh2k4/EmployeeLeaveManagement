using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReviewWebApi.Data;
using ReviewWebApi.DTO;
using ReviewWebApi.Model;

namespace ReviewWebApi.Controller;

[ApiController]
[Route("api/[controller]")]
public class LeaveRequestController : ControllerBase
{
    private readonly ApplicationDBContext _context;

    public LeaveRequestController(ApplicationDBContext context)
    {
        _context = context;
    }

    [HttpPost("apply")]
    public async Task<IActionResult> ApplyLeave([FromBody] ApplyLeaveDto dto)
    {
        var employee = await _context.Employees.FindAsync(dto.EmployeeId);
        if (employee == null || !employee.IsActive)
            return BadRequest("Employee does not exist or is inactive.");

        if (dto.FromDate.Date > dto.ToDate.Date)
            return BadRequest("FromDate must be before ToDate.");

        bool overlap = await _context.LeaveRequests.AnyAsync(l =>
            l.EmployeeId == dto.EmployeeId &&
            l.Status == "Approved" &&
            dto.FromDate.Date <= l.ToDate &&
            dto.ToDate.Date >= l.FromDate);

        if (overlap)
            return BadRequest("Overlapping leave exists.");

        var leave = new LeaveRequests
        {
            EmployeeId = dto.EmployeeId,
            FromDate = dto.FromDate.Date,
            ToDate = dto.ToDate.Date
        };

        _context.LeaveRequests.Add(leave);
        await _context.SaveChangesAsync();

        return Ok(leave);
    }

    [HttpGet]
    public async Task<IActionResult> ViewLeaves()
    {
        return Ok(await _context.LeaveRequests.Include(l => l.Employee).ToListAsync());
    }

    [HttpPut("decision")]
    public async Task<IActionResult> Decide(int managerId, int requestId, string decision, string? comments)
    {
        var manager = await _context.Employees.FindAsync(managerId);
        if (manager == null || manager.EmployeeRole != "Manager")
            return Unauthorized();

        var leave = await _context.LeaveRequests.FindAsync(requestId);
        if (leave == null || leave.Status != "Pending")
            return BadRequest();

        leave.Status = decision;
        leave.ManagerComments = comments;

        await _context.SaveChangesAsync();
        return Ok(leave);
    }

    [HttpDelete("cancel/{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var leave = await _context.LeaveRequests.FindAsync(id);
        if (leave == null || leave.Status != "Pending")
            return BadRequest();

        leave.Status = "Cancelled";
        await _context.SaveChangesAsync();

        return Ok(leave);
    }

    [HttpGet("report/total")]
    public async Task<IActionResult> TotalLeaves()
    {
        var data = await _context.LeaveRequests
            .Where(l => l.Status == "Approved")
            .GroupBy(l => l.EmployeeId)
            .Select(g => new { EmployeeId = g.Key, Count = g.Count() })
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("report/status")]
    public async Task<IActionResult> StatusReport()
    {
        var data = await _context.LeaveRequests
            .GroupBy(l => l.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return Ok(data);
    }
}