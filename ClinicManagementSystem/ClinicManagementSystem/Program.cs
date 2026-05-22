using Microsoft.EntityFrameworkCore;
using ClinicManagementSystem;

using (var context = new ClinicContext())
{
    context.Database.EnsureCreated();

    if (!context.Doctors.Any())
    {
        var doc1 = new Doctor { Name = "Dr. Mohamed Ali", Specialization = "Cardiology", Salary = 20000 };
        var doc2 = new Doctor { Name = "Dr. Sarah Ahmed", Specialization = "Pediatrics", Salary = 15000 };
        var pat1 = new Patient { Name = "Ahmed Hassan", Age = 35, Phone = "01012345678" };
        var pat2 = new Patient { Name = "Mona Mahmoud", Age = 25, Phone = "01122334455" };

        context.Doctors.AddRange(doc1, doc2);
        context.Patients.AddRange(pat1, pat2);
        context.SaveChanges();

        context.Appointments.Add(new Appointment
        {
            Date = DateTime.Now,
            Status = "Confirmed",
            DoctorId = doc1.Id,
            PatientId = pat1.Id
        });
        context.SaveChanges();
    }

    var allAppts = context.Appointments
        .AsNoTracking()
        .Include(a => a.Doctor)
        .Include(a => a.Patient)
        .ToList();

    var doctorsBySalary = context.Doctors
        .AsNoTracking()
        .OrderByDescending(d => d.Salary)
        .ToList();

    var olderPatients = context.Patients
        .AsNoTracking()
        .Where(p => p.Age > 30)
        .ToList();

    var doctorStats = context.Doctors
        .AsNoTracking()
        .Select(d => new { d.Name, Count = d.Appointments.Count() })
        .ToList();

    var topDoctor = context.Doctors
        .OrderByDescending(d => d.Appointments.Count())
        .FirstOrDefault();

    Console.WriteLine("--- Clinic Management System Results ---");
    Console.WriteLine($"Total Appointments: {allAppts.Count}");

    foreach (var appt in allAppts)
    {
        Console.WriteLine($"Date: {appt.Date}, Doctor: {appt.Doctor?.Name}, Patient: {appt.Patient?.Name}");
    }

    if (doctorsBySalary.Any())
    {
        Console.WriteLine($"Highest Salary: {doctorsBySalary.First().Name} - {doctorsBySalary.First().Salary}");
    }

    Console.WriteLine($"Patients over 30: {olderPatients.Count}");

    if (topDoctor != null)
    {
        Console.WriteLine($"Top Doctor: {topDoctor.Name}");
    }

    Console.WriteLine("\nExecution Finished. Press any key to exit.");
    Console.ReadKey();
}