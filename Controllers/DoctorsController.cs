using ClinicApi_Session03.Data;
using ClinicApi_Session03.Dtos;
using ClinicApi_Session03.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicApi_Session03.Controllers;

[ApiController]
[Route("api/doctors")]
public class DoctorsController : ControllerBase
{
    private readonly ClinicDbContext _db;

    public DoctorsController(ClinicDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<DoctorResponse>>> GetAll()
    {
        var doctors = await _db.Doctors
            .OrderBy(d => d.Id)
            .Select(d => new DoctorResponse(d.Id, d.FullName, d.Specialty))
            .ToListAsync();

        return Ok(doctors);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorResponse>> GetById(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);

        if (doctor is null)
        {
            return NotFound(new { message = $"Doctor {id} was not found." });
        }

        return Ok(DoctorResponse.From(doctor));
    }

    [HttpPost]
    public async Task<ActionResult<DoctorResponse>> Create(CreateDoctorRequest request)
    {
        var doctor = new Doctor
        {
            FullName = request.FullName,
            Specialty = request.Specialty
        };

        _db.Doctors.Add(doctor);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, DoctorResponse.From(doctor));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);

        if (doctor is null)
        {
            return NotFound(new { message = $"Doctor {id} was not found." });
        }

        var hasUpcomingAppointments = await _db.Appointments.AnyAsync(a =>
            a.DoctorId == id &&
            a.Status == AppointmentStatus.Scheduled &&
            a.StartTime > DateTime.Now);

        if (hasUpcomingAppointments)
        {
            return Conflict(new { message = $"Doctor {id} has upcoming appointments and cannot be deleted." });
        }

        _db.Doctors.Remove(doctor);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
