using MedicalRobot.API.Models;

public class Report
{
    public int ReportId { get; set; }   // ✅ FIXED (NOT NULL)
    public int PatientId { get; set; }
    public int DoctorId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Patient? Patient { get; set; }
    public User? Doctor { get; set; }
}