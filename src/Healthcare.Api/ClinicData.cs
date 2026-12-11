using System.Collections.Concurrent;
public record Patient(int Id, string Name);
public record PatientInput(string Name);
public record Doctor(int Id, string Name, string Specialty);
public record Appointment(int Id, int PatientId, int DoctorId, DateTimeOffset StartsAt, string Status);
public record BookingInput(int PatientId, int DoctorId, DateTimeOffset StartsAt);
public static class ClinicData {
 public static readonly object Gate = new();
 public static readonly ConcurrentDictionary<int, Patient> Patients = new(new[] { new KeyValuePair<int,Patient>(1, new(1,"Demo Patient")) });
 public static readonly Doctor[] Doctors = [new(1,"Dr. Demo Green","General practice"), new(2,"Dr. Demo Blue","Pediatrics")];
 public static readonly ConcurrentDictionary<int, Appointment> Appointments = new();
 public static int PatientId = 1;
 public static int AppointmentId;
}
