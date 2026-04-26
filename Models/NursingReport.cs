public class NursingReport
{
    public int NursingReportId { get; set; }
    public int PatientId { get; set; }

    public string NurseUserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}