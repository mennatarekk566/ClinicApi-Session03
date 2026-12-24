using ClinicApi_Session03.Models;

namespace ClinicApi_Session03.Data;

public static class SeedData
{
    public static void Initialize(ClinicDbContext db)
    {
        if (db.Doctors.Any() || db.Patients.Any())
        {
            return;
        }

        var hassan = new Doctor { FullName = "Dr. Hassan Ali", Specialty = "Cardiology" };
        var mona = new Doctor { FullName = "Dr. Mona Fathy", Specialty = "Dermatology" };
        var omar = new Patient { FullName = "Omar Khaled", Phone = "01000000001" };
        var salma = new Patient { FullName = "Salma Nabil", Phone = "01000000002" };

        db.Doctors.AddRange(hassan, mona);
        db.Patients.AddRange(omar, salma);
        db.SaveChanges();

        var tomorrow = DateTime.Today.AddDays(1).AddHours(10);
        var lastWeek = DateTime.Today.AddDays(-7).AddHours(12);

        db.Appointments.AddRange(
            new Appointment
            {
                PatientId = omar.Id,
                DoctorId = hassan.Id,
                StartTime = tomorrow,
                EndTime = tomorrow.AddMinutes(30),
                Status = AppointmentStatus.Scheduled
            },
            new Appointment
            {
                PatientId = omar.Id,
                DoctorId = mona.Id,
                StartTime = lastWeek,
                EndTime = lastWeek.AddMinutes(30),
                Status = AppointmentStatus.Completed
            });

        db.SaveChanges();
    }
}
