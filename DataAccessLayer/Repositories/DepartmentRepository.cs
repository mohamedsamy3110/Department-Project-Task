using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Data;
using DataAccessLayer.Models;

namespace DataAccessLayer.Repositories;

public class DepartmentRepository : IRepository<Department>
{
    private readonly ApplicationDbContext _context;

    public DepartmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _context.Departments.ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _context.Departments.FindAsync(id);
    }

    public async Task AddAsync(Department entity)
    {
        await _context.Departments.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Department entity)
    {
        _context.Departments.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department != null)
        {
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> IsNameUniqueAsync(string name, int? excludeId = null)
    {
        if (excludeId.HasValue)
        {
            return !await _context.Departments.AnyAsync(d => d.Name == name && d.DeptId != excludeId.Value);
        }
        return !await _context.Departments.AnyAsync(d => d.Name == name);
    }
}
