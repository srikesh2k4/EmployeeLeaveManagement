using Microsoft.EntityFrameworkCore;
using ReviewWebApi.Model;

namespace ReviewWebApi.Data;

public class ApplicationDBContext : DbContext
{
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<LeaveRequests> LeaveRequests { get; set; }
}