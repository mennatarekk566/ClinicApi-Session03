using ClinicApi_Session03.Data;
using ClinicApi_Session03.Dtos;
using ClinicApi_Session03.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicApi_Session03.Controllers;

[ApiController]
[Route("api/patients")]
public class PatientsController : ControllerBase
{
    private readonly ClinicDbContext _db;

    public PatientsController(ClinicDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<PatientResponse>>> GetAll()
    {
        var patients = await _db.Patients
            .OrderBy(p => p.Id)
            .Select(p => new PatientResponse(p.Id, p.FullName, p.Phone))
            .ToListAsync();

        return Ok(patients);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PatientResponse>> GetById(int id)
    {
        var patient = await _db.Patients.FindAsync(id);

        if (patient is null)
        {
            return NotFound(new { message = $"Patient {id} was not found." });
        }

        return Ok(PatientResponse.From(patient));
    }

    [HttpPost]
    public async Task<ActionResult<PatientResponse>> Create(CreatePatientRequest request)
    {
        var patient = new Patient
        {
            FullName = request.FullName,
            Phone = request.Phone
        };

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, PatientResponse.From(patient));
    }

    [HttpGet("{id:int}/appointments")]
    public async Task<ActionResult<List<AppointmentResponse>>> GetAppointments(int id)
    {
        var patientExists = await _db.Patients.AnyAsync(p => p.Id == id);

        if (!patientExists)
        {
            return NotFound(new { message = $"Patient {id} was not found." });
        }

        var appointments = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.PatientId == id)
            .OrderBy(a => a.StartTime)
            .ToListAsync();

        return Ok(appointments.Select(AppointmentResponse.From).ToList());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await _db.Patients.FindAsync(id);

        if (patient is null)
        {
            return NotFound(new { message = $"Patient {id} was not found." });
        }

        var hasAppointments = await _db.Appointments.AnyAsync(a => a.PatientId == id);

        if (hasAppointments)
        {
            return Conflict(new { message = $"Patient {id} has appointments and cannot be deleted." });
        }

        _db.Patients.Remove(patient);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
