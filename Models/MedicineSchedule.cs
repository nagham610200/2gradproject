namespace MedicalRobot.API.Models
{
    public class MedicineSchedule
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = default!;

        public int NurseId { get; set; }
        public User Nurse { get; set; } = default!;

        public string MedicineName { get; set; } = string.Empty;
        public string Dose { get; set; } = string.Empty;

        public DateTime ScheduledTime { get; set; }

        public bool IsGiven { get; set; } = false;
        public DateTime? GivenAt { get; set; }
    }
}