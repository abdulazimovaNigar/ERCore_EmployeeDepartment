using Microsoft.EntityFrameworkCore;
using CompanyApp.Models;

namespace CompanyApp
{
    public class AppDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=THINKPAD_T15NA\\SQLEXPRESS;Database=CompanyDb;Trusted_Connection=true;TrustServerCertificate=true;");
        }
    }
}
