using BusinessLayer.DTOs;
using DataAccessLayer.Models;

namespace BusinessLayer.Services;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDetailsDto>> GetAllDepartmentsAsync();
    Task<Department?> GetDepartmentByIdAsync(int id);
    Task<Department> CreateDepartmentAsync(Department department);
    Task UpdateDepartmentAsync(Department department);
    Task DeleteDepartmentAsync(int id);
    Task<EmployeeDetailsDto> GetEmployeeDetailsAsync(string name);
}
