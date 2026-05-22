namespace ClinicManagementSystem
{
    public class Prescription
    {
        public int Id { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;

        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;
    }
}