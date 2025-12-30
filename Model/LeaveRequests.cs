using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReviewWebApi.Model;

[Table("LeaveRequests", Schema = "EmployeeLeaveManagementSchema")]
public class LeaveRequests
{
    [Key]
    public int RequestId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    [Column(TypeName = "date")]
    public DateTime FromDate { get; set; }

    [Required]
    [Column(TypeName = "date")]
    public DateTime ToDate { get; set; }

    [Required]
    public string Status { get; set; } = "Pending";

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime AppliedDate { get; set; }

    public string? ManagerComments { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime CreatedAt { get; set; }

    public Employee Employee { get; set; } = null!;
}