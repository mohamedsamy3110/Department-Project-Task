namespace BusinessLayer.DTOs;

public class DepartmentDetailsDto
{
    public string Name { get; set; } = string.Empty;
    public string Manager { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int NumOfStd { get; set; }
    public string Color { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
