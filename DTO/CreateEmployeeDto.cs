namespace ReviewWebApi.DTO;

public class CreateEmployeeDto
{
    public string Name { get; set; } = null!;
    public string Role { get; set; } = null!;
    public bool IsActive { get; set; }
}