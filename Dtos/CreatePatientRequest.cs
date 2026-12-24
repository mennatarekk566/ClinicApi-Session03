using System.ComponentModel.DataAnnotations;

namespace ClinicApi_Session03.Dtos;

public record CreatePatientRequest(
    [Required, StringLength(100)] string FullName,
    [Required, StringLength(20)] string Phone);
