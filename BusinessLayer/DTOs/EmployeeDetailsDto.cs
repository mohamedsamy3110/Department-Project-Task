namespace BusinessLayer.DTOs;

public class EmployeeDetailsDto
{
    public string Name { get; set; } = string.Empty;
    public string Dept { get; set; } = string.Empty;
    public string Manager { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Skills { get; set; } = string.Empty;
}

