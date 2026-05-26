using EmployeeManagementWeb.Infrastructures.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementWeb.Infrastructures;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<EmpTable> EmpTable => Set<EmpTable>();
    public DbSet<DeptTable> DeptTable => Set<DeptTable>();
    public DbSet<UserTable> UserTable => Set<UserTable>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EmpTable>().HasKey(e => e.Id);
        modelBuilder.Entity<DeptTable>().HasKey(d => d.Id);
        modelBuilder.Entity<UserTable>().HasKey(u => u.Id);

        modelBuilder.Entity<EmpTable>()
            .HasOne(e => e.Dept)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DeptId);
    }
}