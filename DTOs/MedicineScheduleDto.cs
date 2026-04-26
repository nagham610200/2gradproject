namespace MedicalRobot.API.DTOs
{
    public class MedicineScheduleDto
    {

        public int PatientId { get; set; }
        public int NurseId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string Dose { get; set; } = string.Empty;
        public DateTime ScheduledTime { get; set; }
    }
}
