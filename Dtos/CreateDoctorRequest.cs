using System.ComponentModel.DataAnnotations;

namespace ClinicApi_Session03.Dtos;

public record CreateDoctorRequest(
    [Required, StringLength(100)] string FullName,
    [Required, StringLength(100)] string Specialty);
