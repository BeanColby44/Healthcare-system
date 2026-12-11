var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

app.MapGet("/", () => Results.Ok(new
{
    name = "Healthcare System API",
    version = "0.1.0",
    health = "/health"
}));

// Liveness only. Database readiness checks will be added with persistence.
app.MapHealthChecks("/health");

app.MapGet("/api/patients", () => ClinicData.Patients.Values.OrderBy(p => p.Id));

app.MapGet("/api/patients/{id:int}", (int id) => ClinicData.Patients.TryGetValue(id, out var p) ? Results.Ok(p) : Results.NotFound());

app.MapPost("/api/patients", (PatientInput input) => {
 if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Trim().Length > 100) return Results.BadRequest("Name must contain 1-100 characters.");
 var id = Interlocked.Increment(ref ClinicData.PatientId); var p = new Patient(id,input.Name.Trim()); ClinicData.Patients[id]=p; return Results.Created($"/api/patients/{id}",p);
});

app.MapPut("/api/patients/{id:int}", (int id, PatientInput input) => {
 if (string.IsNullOrWhiteSpace(input.Name) || input.Name.Trim().Length > 100) return Results.BadRequest("Name must contain 1-100 characters.");
 lock(ClinicData.Gate) { if(!ClinicData.Patients.ContainsKey(id)) return Results.NotFound(); var p=new Patient(id,input.Name.Trim()); ClinicData.Patients[id]=p; return Results.Ok(p); }
});

app.MapDelete("/api/patients/{id:int}", (int id) => { lock(ClinicData.Gate) {
 if(ClinicData.Appointments.Values.Any(a=>a.PatientId==id)) return Results.Conflict("Patient has appointment history.");
 return ClinicData.Patients.TryRemove(id,out _) ? Results.NoContent() : Results.NotFound();
}});

app.MapGet("/api/doctors", () => ClinicData.Doctors);

app.MapGet("/api/doctors/{id:int}", (int id) => ClinicData.Doctors.FirstOrDefault(d=>d.Id==id) is {} d ? Results.Ok(d) : Results.NotFound());

app.MapGet("/api/doctors/search", (string? specialty) => ClinicData.Doctors.Where(d=>string.IsNullOrWhiteSpace(specialty) || d.Specialty.Contains(specialty,StringComparison.OrdinalIgnoreCase)));

app.MapGet("/api/appointments", () => ClinicData.Appointments.Values.OrderBy(a=>a.StartsAt));

app.MapGet("/api/appointments/{id:int}", (int id) => ClinicData.Appointments.TryGetValue(id,out var a) ? Results.Ok(a) : Results.NotFound());

app.MapPost("/api/appointments", (BookingInput input) => { lock(ClinicData.Gate) {
 if(!ClinicData.Patients.ContainsKey(input.PatientId) || !ClinicData.Doctors.Any(d=>d.Id==input.DoctorId)) return Results.BadRequest("Unknown patient or doctor.");
 if(input.StartsAt<=DateTimeOffset.UtcNow || input.StartsAt>DateTimeOffset.UtcNow.AddYears(1)) return Results.BadRequest("Choose a future time within one year.");
 if(ClinicData.Appointments.Values.Any(a=>a.Status=="Booked" && (a.DoctorId==input.DoctorId || a.PatientId==input.PatientId) && Math.Abs((a.StartsAt-input.StartsAt).TotalMinutes)<30)) return Results.Conflict("Doctor or patient already booked in this thirty-minute slot.");
 var id=Interlocked.Increment(ref ClinicData.AppointmentId); var a=new Appointment(id,input.PatientId,input.DoctorId,input.StartsAt,"Booked"); ClinicData.Appointments[id]=a; return Results.Created($"/api/appointments/{id}",a);
}});

app.MapPost("/api/appointments/{id:int}/cancel", (int id) => { lock(ClinicData.Gate) {
 if(!ClinicData.Appointments.TryGetValue(id,out var a)) return Results.NotFound();
 if(a.Status!="Booked") return Results.Conflict("Only booked appointments can be cancelled.");
 var changed=a with {Status="Cancelled"}; ClinicData.Appointments[id]=changed; return Results.Ok(changed);
}});

app.MapPost("/api/appointments/{id:int}/complete", (int id) => { lock(ClinicData.Gate) {
 if(!ClinicData.Appointments.TryGetValue(id,out var a)) return Results.NotFound();
 if(a.Status!="Booked" || a.StartsAt>DateTimeOffset.UtcNow) return Results.Conflict("Only started, booked appointments can be completed.");
 var changed=a with {Status="Completed"}; ClinicData.Appointments[id]=changed; return Results.Ok(changed);
}});

app.MapGet("/api/patients/{id:int}/appointments", (int id) => ClinicData.Patients.ContainsKey(id) ? Results.Ok(ClinicData.Appointments.Values.Where(a=>a.PatientId==id).OrderBy(a=>a.StartsAt)) : Results.NotFound());

app.MapGet("/api/summary", () => new { patients=ClinicData.Patients.Count, doctors=ClinicData.Doctors.Length, booked=ClinicData.Appointments.Values.Count(a=>a.Status=="Booked"), cancelled=ClinicData.Appointments.Values.Count(a=>a.Status=="Cancelled"), completed=ClinicData.Appointments.Values.Count(a=>a.Status=="Completed") });

app.MapGet("/api/clinic", () => new { name="Demo Clinic", syntheticDataOnly=true, persistence="Memory only; resets on restart", appointmentMinutes=30 });

app.MapGet("/api/patients/search", (string? name) => ClinicData.Patients.Values.Where(p=>string.IsNullOrWhiteSpace(name) || p.Name.Contains(name,StringComparison.OrdinalIgnoreCase)).OrderBy(p=>p.Id));

app.UseStaticFiles();

app.Run();
