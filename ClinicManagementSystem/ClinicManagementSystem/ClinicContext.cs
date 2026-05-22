using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem
{
    public class ClinicContext : DbContext
    {
        public ClinicContext() { }

        public ClinicContext(DbContextOptions<ClinicContext> options) : base(options) { }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.\\SQLEXPRESS;Database=ClinicDb;Trusted_Connection=True;TrustServerCertificate=True;"
                );
            }
        }
    }
}