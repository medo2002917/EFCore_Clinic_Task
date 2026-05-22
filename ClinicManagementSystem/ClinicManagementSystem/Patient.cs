using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int Age { get; set; }

        public string Phone { get; set; } = string.Empty;

        public List<Appointment> Appointments { get; set; } = new();
    }
}