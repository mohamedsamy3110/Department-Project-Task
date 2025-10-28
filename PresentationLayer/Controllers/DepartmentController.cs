using Microsoft.AspNetCore.Mvc;
using BusinessLayer.DTOs;
using BusinessLayer.Services;
using DataAccessLayer.Models;
using PresentationLayer.Filters;

namespace PresentationLayer.Controllers;

[Route("api/[controller]")]
[ApiController]
[AddAuthorHeader]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentDetailsDto>>> GetAll()
    {
        var departments = await _departmentService.GetAllDepartmentsAsync();
        return Ok(departments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Department>> GetDepartment(int id)
    {
        var department = await _departmentService.GetDepartmentByIdAsync(id);

        if (department == null)
        {
            return NotFound(new { Message = $"Department with ID {id} not found" });
        }

        return Ok(department);
    }

    [HttpPost]
    [LocationFilter]
    public async Task<ActionResult<Department>> CreateDepartment([FromBody] Department department)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var createdDepartment = await _departmentService.CreateDepartmentAsync(department);
            return CreatedAtAction(nameof(GetDepartment), new { id = createdDepartment.DeptId }, createdDepartment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [LocationFilter]
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] Department department)
    {
        if (id != department.DeptId)
        {
            return BadRequest(new { Message = "ID mismatch" });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            await _departmentService.UpdateDepartmentAsync(department);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var department = await _departmentService.GetDepartmentByIdAsync(id);
        if (department == null)
        {
            return NotFound(new { Message = $"Department with ID {id} not found" });
        }

        await _departmentService.DeleteDepartmentAsync(id);
        return NoContent();
    }

    [HttpGet("empdetails")]
    public async Task<ActionResult<EmployeeDetailsDto>> GetEmpDetails([FromQuery] string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return BadRequest(new { Message = "Name parameter is required" });
        }

        var empDetails = await _departmentService.GetEmployeeDetailsAsync(name);
        return Ok(empDetails);
    }
}
