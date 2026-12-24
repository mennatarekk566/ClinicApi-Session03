using ClinicApi_Session03.Models;

namespace ClinicApi_Session03.Dtos;

public record AppointmentResponse(
    int Id,
    int PatientId,
    string PatientName,
    int DoctorId,
    string DoctorName,
    DateTime StartTime,
    DateTime EndTime,
    string Status)
{
    public static AppointmentResponse From(Appointment appointment) =>
        new(appointment.Id,
            appointment.PatientId,
            appointment.Patient?.FullName ?? string.Empty,
            appointment.DoctorId,
            appointment.Doctor?.FullName ?? string.Empty,
            appointment.StartTime,
            appointment.EndTime,
            appointment.Status.ToString());
}
