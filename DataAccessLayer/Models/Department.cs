using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Models;

public class Department
{
    [Key]
    public int DeptId { get; set; }

    [Required(ErrorMessage = "Department name is required")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must contain only letters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required")]
    public string Location { get; set; } = string.Empty;

    public string? AddV1 { get; set; }
    public string? AddV2 { get; set; }
    public string? Manager { get; set; }
    public int NumOfStd { get; set; }
}
