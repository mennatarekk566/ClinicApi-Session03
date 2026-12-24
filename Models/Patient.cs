namespace ClinicApi_Session03.Models;

public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public List<Appointment> Appointments { get; set; } = new();
}
