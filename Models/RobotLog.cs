using MedicalRobot.API.Models;

public class RobotLog
{
    public int LogId { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }

    public string Action { get; set; } = string.Empty;      // FIXED
    public string Parameters { get; set; } = string.Empty;

    public RobotStatus Status { get; set; } = RobotStatus.Queued;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}