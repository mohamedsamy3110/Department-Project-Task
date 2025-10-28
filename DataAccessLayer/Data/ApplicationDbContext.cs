using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Models;

namespace DataAccessLayer.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Department>().HasData(
            new Department
            {
                DeptId = 1,
                Name = "Computer Science",
                Location = "USA",
                Manager = "John Doe",
                NumOfStd = 5,
                AddV1 = "Building A",
                AddV2 = "Floor 2"
            },
            new Department
            {
                DeptId = 2,
                Name = "Mathematics",
                Location = "EG",
                Manager = "Jane Smith",
                NumOfStd = 1,
                AddV1 = "Building B",
                AddV2 = "Floor 3"
            }
        );
    }
}
