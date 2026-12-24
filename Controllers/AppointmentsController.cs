using ClinicApi_Session03.Data;
using ClinicApi_Session03.Dtos;
using ClinicApi_Session03.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicApi_Session03.Controllers;

[ApiController]
[Route("api/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly ClinicDbContext _db;

    public AppointmentsController(ClinicDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<AppointmentResponse>>> GetAll([FromQuery] int? patientId, [FromQuery] int? doctorId)
    {
        var query = _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsQueryable();

        if (patientId.HasValue)
        {
            query = query.Where(a => a.PatientId == patientId.Value);
        }

        if (doctorId.HasValue)
        {
            query = query.Where(a => a.DoctorId == doctorId.Value);
        }

        var appointments = await query.OrderBy(a => a.StartTime).ToListAsync();

        return Ok(appointments.Select(AppointmentResponse.From).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AppointmentResponse>> GetById(int id)
    {
        var appointment = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            return NotFound(new { message = $"Appointment {id} was not found." });
        }

        return Ok(AppointmentResponse.From(appointment));
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentResponse>> Create(CreateAppointmentRequest request)
    {
        if (request.DurationMinutes <= 0)
        {
            return BadRequest(new { message = "DurationMinutes must be greater than zero." });
        }

        var patient = await _db.Patients.FindAsync(request.PatientId);

        if (patient is null)
        {
            return NotFound(new { message = $"Patient {request.PatientId} was not found." });
        }

        var doctor = await _db.Doctors.FindAsync(request.DoctorId);

        if (doctor is null)
        {
            return NotFound(new { message = $"Doctor {request.DoctorId} was not found." });
        }

        var endTime = request.StartTime.AddMinutes(request.DurationMinutes);

        var patientIsBusy = await _db.Appointments.AnyAsync(a =>
            a.PatientId == request.PatientId &&
            a.Status == AppointmentStatus.Scheduled &&
            a.StartTime < endTime &&
            request.StartTime < a.EndTime);

        if (patientIsBusy)
        {
            return Conflict(new { message = "This patient already has a scheduled appointment at that time." });
        }

        var appointment = new Appointment
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            StartTime = request.StartTime,
            EndTime = endTime,
            Status = AppointmentStatus.Scheduled
        };

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        appointment.Patient = patient;
        appointment.Doctor = doctor;

        return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, AppointmentResponse.From(appointment));
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<AppointmentResponse>> UpdateStatus(int id, UpdateAppointmentStatusRequest request)
    {
        var appointment = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null)
        {
            return NotFound(new { message = $"Appointment {id} was not found." });
        }

        if (!Enum.TryParse<AppointmentStatus>(request.Status, true, out var status))
        {
            return BadRequest(new { message = "Status must be Scheduled, Completed or Cancelled." });
        }

        appointment.Status = status;
        await _db.SaveChangesAsync();

        return Ok(AppointmentResponse.From(appointment));
    }
}
