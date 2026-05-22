using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public List<Appointment> Appointments { get; set; } = new();
    }
}