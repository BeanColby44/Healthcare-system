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

app.Run();
