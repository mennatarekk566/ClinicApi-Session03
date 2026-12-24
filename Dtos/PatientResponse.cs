using ClinicApi_Session03.Models;

namespace ClinicApi_Session03.Dtos;

public record PatientResponse(int Id, string FullName, string Phone)
{
    public static PatientResponse From(Patient patient) =>
        new(patient.Id, patient.FullName, patient.Phone);
}
