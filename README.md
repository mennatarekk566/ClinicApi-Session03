# ClinicApi: Session 03 practice task (Patients, Doctors, Appointments)

A small ASP.NET Core Web API for the Session 03 practice task: reception books patients with doctors, and the API keeps the data consistent.

## Stack

- ASP.NET Core Web API, .NET 8, controllers
- Swagger (Swashbuckle), so every endpoint can be tried from the browser
- EF Core 8 with **SQL Server** (LocalDB) and real migrations: the database is created and the tables are migrated automatically on the first run, so there is no setup step
- Request and response DTOs, so the JSON never walks a circle of navigation properties
- No comments in the code

## Run it

```
dotnet run
```

That is all. Swagger opens at **http://localhost:5080/swagger** (the port comes from `Properties/launchSettings.json`). You can also open `ClinicApi-Session03.csproj` in Visual Studio and press F5.

On the first run the app creates the LocalDB database `ClinicApiSession03`, applies the migration in `Migrations/`, and seeds the data below. The connection string lives in `appsettings.json`:

```
Server=(localdb)\MSSQLLocalDB;Database=ClinicApiSession03;Trusted_Connection=True;TrustServerCertificate=True
```

To start from an empty database again: `dotnet ef database drop -f`, then run the app.

## Seeded data

| Id | Patient | Appointments |
|----|---------|--------------|
| 1 | Omar Khaled | a Scheduled one tomorrow 10:00–10:30 with Dr. Hassan Ali, and a Completed one last week with Dr. Mona Fathy |
| 2 | Salma Nabil | none |

| Id | Doctor | Appointments |
|----|--------|--------------|
| 1 | Dr. Hassan Ali (Cardiology) | an upcoming one tomorrow |
| 2 | Dr. Mona Fathy (Dermatology) | only a past one |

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
| GET | `/api/appointments` | list appointments, optional `?patientId=` and `?doctorId=` |
| GET | `/api/appointments/{id}` | one appointment |
| POST | `/api/appointments` | book an appointment, 409 if the patient already has a scheduled appointment that overlaps |
| PATCH | `/api/appointments/{id}/status` | change the status: `Scheduled`, `Completed` or `Cancelled` |

A booking takes `patientId`, `doctorId`, `startTime` and `durationMinutes` (default 30); the API works out `endTime`.

## The four Session 03 rules

| # | Rule | Request | Where it is enforced |
|---|------|---------|----------------------|
| 1 | A patient cannot hold two overlapping **Scheduled** appointments → 409 | `POST /api/appointments` | `Controllers/AppointmentsController.cs` → `Create`: the `patientIsBusy` query compares the new interval with every Scheduled appointment of that patient (`existing.StartTime < newEnd && newStart < existing.EndTime`), then returns `Conflict` |
| 2 | A patient's appointment history, 404 for an unknown patient | `GET /api/patients/{id}/appointments` | `Controllers/PatientsController.cs` → `GetAppointments`: `AnyAsync` on the patient first, `NotFound` when it is missing, then the appointments ordered by `StartTime` |
| 3 | A patient with appointments cannot be deleted → 409 | `DELETE /api/patients/{id}` | `Controllers/PatientsController.cs` → `Delete`: `AnyAsync` on `Appointments` for that patient, then `Conflict` |
| 4 | A doctor with upcoming appointments cannot be deleted → 409 | `DELETE /api/doctors/{id}` | `Controllers/DoctorsController.cs` → `Delete`: `AnyAsync` for `Status == Scheduled` and `StartTime > DateTime.Now`, then `Conflict` |

Two details that keep the rules honest:

- Rule 1 only counts **Scheduled** appointments, so a cancelled or completed slot can be booked again.
- The patient foreign key is `DeleteBehavior.Restrict` in `Data/ClinicDbContext.cs`, so the database itself refuses to delete a patient that still has appointment rows. The doctor foreign key cascades: a doctor can only be deleted once nothing is upcoming, and their old appointment rows go with them.

## Requests that show each 409 and 404

```
POST http://localhost:5080/api/appointments
{ "patientId": 1, "doctorId": 2, "startTime": "<tomorrow>T10:15:00", "durationMinutes": 30 }
```

→ 409 `This patient already has a scheduled appointment at that time.` (Omar's seeded appointment is 10:00–10:30; 10:30 would be accepted)

```
GET http://localhost:5080/api/patients/999/appointments
```

→ 404 `Patient 999 was not found.`

```
GET http://localhost:5080/api/patients/1/appointments
```

→ 200, the two seeded appointments with their doctor names

```
DELETE http://localhost:5080/api/patients/1
```

→ 409 `Patient 1 has appointments and cannot be deleted.` (`DELETE /api/patients/2` returns 204)

```
DELETE http://localhost:5080/api/doctors/1
```

→ 409 `Doctor 1 has upcoming appointments and cannot be deleted.` (`DELETE /api/doctors/2`, past appointment only, returns 204)

The `ClinicApi-Session03.http` file has the same requests ready to send from Visual Studio.

## Project layout

```
Controllers/   PatientsController, DoctorsController, AppointmentsController
Models/        Patient, Doctor, Appointment, AppointmentStatus
Dtos/          request and response records
Data/          ClinicDbContext (EF Core + SQL Server) and SeedData
Migrations/    InitialCreate: Doctors, Patients and Appointments tables
Program.cs     Swagger, DbContext registration, migrate and seed on startup
```
