using BusinessLayer.DTOs;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services;

public class DepartmentService : IDepartmentService
{
    private readonly DepartmentRepository _repository;

    public DepartmentService(DepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DepartmentDetailsDto>> GetAllDepartmentsAsync()
    {
        var departments = await _repository.GetAllAsync();

        return departments.Select(d => new DepartmentDetailsDto
        {
            Name = d.Name,
            Manager = d.Manager ?? string.Empty,
            Location = d.Location,
            NumOfStd = d.NumOfStd,
            Color = d.NumOfStd > 2 ? "red" : "green",
            Message = d.NumOfStd > 2 ? "Overload" : "We need more stds"
        });
    }

    public async Task<Department?> GetDepartmentByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Department> CreateDepartmentAsync(Department department)
    {
        var isUnique = await _repository.IsNameUniqueAsync(department.Name);
        if (!isUnique)
        {
            throw new InvalidOperationException($"Department with name '{department.Name}' already exists.");
        }

        await _repository.AddAsync(department);
        return department;
    }

    public async Task UpdateDepartmentAsync(Department department)
    {
        var isUnique = await _repository.IsNameUniqueAsync(department.Name, department.DeptId);
        if (!isUnique)
        {
            throw new InvalidOperationException($"Department with name '{department.Name}' already exists.");
        }

        await _repository.UpdateAsync(department);
    }

    public async Task DeleteDepartmentAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<EmployeeDetailsDto> GetEmployeeDetailsAsync(string name)
    {
        return await Task.FromResult(new EmployeeDetailsDto
        {
            Name = name,
            Dept = "Computer Science",
            Manager = "John Doe",
            Date = DateTime.Now,
            Skills = "C#, ASP.NET Core, Entity Framework"
        });
    }
}
