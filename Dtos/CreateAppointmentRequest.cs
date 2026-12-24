namespace ClinicApi_Session03.Dtos;

public record CreateAppointmentRequest(
    int PatientId,
    int DoctorId,
    DateTime StartTime,
    int DurationMinutes = 30);
