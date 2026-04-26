namespace MedicalRobot.API.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Patient> PatientsAsDoctor { get; set; } = new List<Patient>();
        public ICollection<Patient> PatientsAsNurse { get; set; } = new List<Patient>();
        public ICollection<Patient> PatientAccounts { get; set; } = new List<Patient>();

        public ICollection<Report> ReportsWritten { get; set; } = new List<Report>();

        public ICollection<ChatMessages> SentMessages { get; set; } = new List<ChatMessages>();
        public ICollection<ChatMessages> ReceivedMessages { get; set; } = new List<ChatMessages>();
    }
}