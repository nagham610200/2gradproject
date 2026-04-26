namespace MedicalRobot.API.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;

        public int? UserId { get; set; }
        public User? User { get; set; }

        public int? DoctorId { get; set; }
        public User? Doctor { get; set; }

        public int? NurseId { get; set; }
        public User? Nurse { get; set; }

        public ICollection<VitalSign> VitalSigns { get; set; } = new List<VitalSign>();
        public ICollection<NursingReport> NursingReports { get; set; } = new List<NursingReport>();
    }
}