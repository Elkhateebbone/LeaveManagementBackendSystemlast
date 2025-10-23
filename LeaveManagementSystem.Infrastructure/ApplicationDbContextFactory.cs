using LeaveManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LeaveManagementSystem.Infrastructure
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=KH\\SQLEXPRESS;Database=LeaveManagementSystemDB;Trusted_Connection=True;TrustServerCertificate=True;",
                b => b.MigrationsAssembly("LeaveManagementSystem.Infrastructure")
            );

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
