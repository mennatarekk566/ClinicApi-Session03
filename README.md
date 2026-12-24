# ClinicApi — Session 03 practice task (Patients, Doctors, Appointments)

A small ASP.NET Core Web API for the Session 03 practice task: patients book appointments, and the API keeps the data consistent.

- .NET 8, controllers, Swagger
- EF Core with **SQLite**, so it runs with no database setup (a `clinic.db` file is created on first run)
- Seed data on first run: 2 doctors, 2 patients, 2 appointments
- No comments in the code

## Run it

```
dotnet restore
dotnet run
```

Swagger opens at **http://localhost:5080/swagger**.

If you want a clean database, stop the app, delete `clinic.db`, and run it again.

## Seeded data

| Id | Patient | Notes |
|----|---------|-------|
| 1 | Omar Khaled | has a Scheduled appointment tomorrow 10:00–10:30 with Dr. Hassan Ali, and a Completed one last week with Dr. Mona Fathy |
| 2 | Salma Nabil | no appointments |

| Id | Doctor | Notes |
|----|--------|-------|
| 1 | Dr. Hassan Ali (Cardiology) | has an upcoming appointment tomorrow |
| 2 | Dr. Mona Fathy (Dermatology) | only has a past appointment |

## Endpoints

| Method | Route | What it does |
|--------|-------|--------------|
| GET | `/api/patients` | list patients |
| GET | `/api/patients/{id}` | one patient, 404 if unknown |
| POST | `/api/patients` | create a patient |
| GET | `/api/patients/{id}/appointments` | a patient's appointment history, 404 if the patient is unknown |
| DELETE | `/api/patients/{id}` | delete a patient, 409 if the patient has appointments |
| GET | `/api/doctors` | list doctors |
| GET | `/api/doctors/{id}` | one doctor, 404 if unknown |
| POST | `/api/doctors` | create a doctor |
| DELETE | `/api/doctors/{id}` | delete a doctor, 409 if the doctor has upcoming appointments |
| GET | `/api/appointments` | list appointments, optional `?patientId=` / `?doctorId=` |
| GET | `/api/appointments/{id}` | one appointment |
| POST | `/api/appointments` | book an appointment, 409 if the patient already has a scheduled appointment that overlaps |
| PATCH | `/api/appointments/{id}/status` | change the status: `Scheduled`, `Completed` or `Cancelled` |

An appointment is booked with `patientId`, `doctorId`, `startTime` and `durationMinutes` (default 30). The API works out `endTime` from the start time and the duration.

## The four rules, and where each one is enforced

| # | Rule | Endpoint | Where in the code |
|---|------|----------|-------------------|
| 1 | A patient cannot hold two overlapping **Scheduled** appointments → 409 | `POST /api/appointments` | `Controllers/AppointmentsController.cs`, `Create`: the `patientIsBusy` query compares the new interval with every existing `Scheduled` appointment of that patient (`existing.StartTime < newEnd` and `newStart < existing.EndTime`), then returns `Conflict` |
| 2 | Patient history, 404 for an unknown patient | `GET /api/patients/{id}/appointments` | `Controllers/PatientsController.cs`, `GetAppointments`: `AnyAsync` on the patient first, `NotFound` when it is missing, then the appointments ordered by `StartTime` |
| 3 | A patient with appointments cannot be deleted → 409 | `DELETE /api/patients/{id}` | `Controllers/PatientsController.cs`, `Delete`: `AnyAsync` on `Appointments` for that patient, then `Conflict` |
| 4 | A doctor with upcoming appointments cannot be deleted → 409 | `DELETE /api/doctors/{id}` | `Controllers/DoctorsController.cs`, `Delete`: `AnyAsync` for `Status == Scheduled` and `StartTime > DateTime.Now`, then `Conflict` |

Two more things that keep the rules honest:

- **Rule 1 only counts `Scheduled` appointments.** A cancelled or completed appointment does not block the same time slot.
- **The patient foreign key is `DeleteBehavior.Restrict`** in `Data/ClinicDbContext.cs`, so the database itself refuses to delete a patient that still has appointment rows. The doctor foreign key cascades: a doctor can only be deleted once they have no upcoming appointments, and their old appointment rows go with them.

## Trying the rules by hand

Book an appointment that overlaps Omar's 10:00 appointment tomorrow:

```
curl -X POST http://localhost:5080/api/appointments -H "Content-Type: application/json" ^
  -d "{\"patientId\":1,\"doctorId\":2,\"startTime\":\"2026-12-25T10:15:00\",\"durationMinutes\":30}"
```

→ `409 Conflict`

```
curl http://localhost:5080/api/patients/999/appointments
```

→ `404 Not Found`

```
curl -X DELETE http://localhost:5080/api/patients/1
```

→ `409 Conflict` (patient 1 has appointments)

```
curl -X DELETE http://localhost:5080/api/doctors/1
```

→ `409 Conflict` (doctor 1 has an upcoming appointment), while doctor 2 with only a past appointment returns `204`.

The `ClinicApi-Session03.http` file has the same requests ready to send from Visual Studio.

## Project layout

```
Controllers/   PatientsController, DoctorsController, AppointmentsController
Models/        Patient, Doctor, Appointment, AppointmentStatus
Dtos/          request and response records (no entity is returned directly)
Data/          ClinicDbContext (EF Core + SQLite) and SeedData
Program.cs     Swagger, DbContext registration, EnsureCreated + seed on startup
```

DTOs are used for the responses so that the JSON never tries to walk a circle of navigation properties (patient → appointments → patient).
