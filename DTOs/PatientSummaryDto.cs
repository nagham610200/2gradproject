namespace MedicalRobot.API.DTOs
{
    public class PatientSummaryDto
    {
        public int PatientId { get; set; }
        public string FullName { get; set; }
        public string RoomNumber { get; set; }
        public string Status { get; set; }
    }
}
