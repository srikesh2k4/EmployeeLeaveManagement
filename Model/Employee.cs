using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReviewWebApi.Model;

[Table("Employee", Schema = "EmployeeLeaveManagementSchema")]
public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    [Required]
    public string EmployeeRole { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}