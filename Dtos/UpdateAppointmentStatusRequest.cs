using System.ComponentModel.DataAnnotations;

namespace ClinicApi_Session03.Dtos;

public record UpdateAppointmentStatusRequest([Required] string Status);
