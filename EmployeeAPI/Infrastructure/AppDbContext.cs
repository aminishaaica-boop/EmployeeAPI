using EmployeeAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Infrastructure
{
   
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<EmployeeAddress> EmployeeAddresses => Set<EmployeeAddress>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            // ONE-TO-ONE : Employee (parent) <-> EmployeeAddress (child)
            b.Entity<Employee>()
                .HasOne(e => e.Address)
                .WithOne(a => a.Employee)
                .HasForeignKey<EmployeeAddress>(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // ONE-TO-MANY : Department (parent) -> Employees (child)
            b.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Employee>().HasIndex(e => e.EmployeeCode).IsUnique();
            b.Entity<Employee>().Property(e => e.Salary).HasPrecision(18, 2);
            b.Entity<User>().HasIndex(u => u.Username).IsUnique();

            b.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT" },
                new Department { Id = 2, Name = "HR" },
                new Department { Id = 3, Name = "Finance" },
                new Department { Id = 4, Name = "Sales" });

            // Login -> username: admin | password: Admin@123
            b.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = "e86f78a8a3caf0b60d8e74e5942aa6d86dc150cd3c03338aef25b7d2d7e3acc7"
                });
        }
    }
}
