# Healthcare System

A small C# / ASP.NET Core .NET 10 clinic demo. Uses in-memory synthetic patients, two demo doctors, and thirty-minute appointments. Data resets on restart. No database, login, or real patient data is supported. Run only on localhost.

## Run

```powershell
dotnet build Healthcare.slnx --configuration Release
dotnet run --project src/Healthcare.Api --launch-profile http
```

If installed locally, replace `dotnet` with `.tools/dotnet/dotnet.exe`.
Open http://localhost:5080/index.html for the dashboard. Add a demo patient, then book using the displayed patient and doctor IDs. Times entered in the browser are converted from local time to UTC.

## API

- GET `/health`, `/api/clinic`, `/api/summary`
- GET/POST `/api/patients`; GET/PUT/DELETE `/api/patients/{id}`
- GET `/api/patients/search?name=demo`
- GET `/api/doctors`, `/api/doctors/{id}`, `/api/doctors/search?specialty=general`
- GET/POST `/api/appointments`; GET `/api/appointments/{id}`
- POST `/api/appointments/{id}/cancel` or `/complete`
- GET `/api/patients/{id}/appointments`

Patient request body: `{"name":"Synthetic Person"}`. Booking body: `{"patientId":1,"doctorId":1,"startsAt":"<future ISO-8601 timestamp with offset>"}`.

Bookings must be within one year. Overlapping thirty-minute bookings for either patient or doctor return 409. Cancellation and completion only apply to booked appointments; completion also requires the start time to have passed. Patients with appointment history cannot be deleted. Missing records return 404, invalid inputs 400.

## Validation and attribution

Release builds and live API regression checks were run for each increment. Run `python scripts/check-demo.py` to build and execute the live API regression suite (Python 3 required). Automated GitHub workflows are not configured because the publishing credential lacks workflow permission. `scripts/smoke-test.ps1` checks the foundation endpoints against a running server.

Codex contributions are credited in commits. Merged PRs and recognized co-authorship do not guarantee GitHub achievement credit. See [delivery history](docs/ROADMAP.md).
