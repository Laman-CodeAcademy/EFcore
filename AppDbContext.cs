using EFcoretax.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFcoretax;

internal class AppDbContext:DbContext
{
    public DbSet<Employee> Employees { get;set; }
    public DbSet<Department> Departments { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=DESKTOP-6RSN6F9\SQLEXPRESS;Database=EFCore;Trusted_Connection=true;TrustServerCertificate=true");
        base.OnConfiguring(optionsBuilder);
    }
}

