using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReviewWebApi.Data;
using ReviewWebApi.DTO;
using ReviewWebApi.Model;

namespace ReviewWebApi.Controller;

[ApiController]
[Route("api/[controller]")]
public class EmployeeController : ControllerBase
{
    private readonly ApplicationDBContext _context;

    public EmployeeController(ApplicationDBContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeDto dto)
    {
        if (dto.Role != "Employee" && dto.Role != "Manager" && dto.Role != "HR")
            return BadRequest("Invalid role.");

        var employee = new Employee
        {
            Name = dto.Name,
            EmployeeRole = dto.Role,
            IsActive = dto.IsActive
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return Ok(employee);
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        return Ok(await _context.Employees.ToListAsync());
    }
}