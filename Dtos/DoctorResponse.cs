using ClinicApi_Session03.Models;

namespace ClinicApi_Session03.Dtos;

public record DoctorResponse(int Id, string FullName, string Specialty)
{
    public static DoctorResponse From(Doctor doctor) =>
        new(doctor.Id, doctor.FullName, doctor.Specialty);
}
