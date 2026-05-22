using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ClinicManagementSystem
{
    public class ClinicContextFactory : IDesignTimeDbContextFactory<ClinicContext>
    {
        public ClinicContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ClinicContext>();
            optionsBuilder.UseSqlServer(
                "Server=.\\SQLEXPRESS;Database=ClinicDb;Trusted_Connection=True;TrustServerCertificate=True;"
            );
            return new ClinicContext(optionsBuilder.Options);
        }
    }
}