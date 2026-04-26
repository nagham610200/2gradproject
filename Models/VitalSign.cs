using System;

namespace MedicalRobot.API.Models
{
    public class VitalSign
    {
        public int VitalSignId { get; set; }
        public int PatientId { get; set; }             // FK إلى Patient
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
        public double Temperature { get; set; }
        public int HeartRate { get; set; }
        public string BloodPressure { get; set; }      // "120/80"
        public int OxygenSaturation { get; set; }      // SpO2 %
        public int RecordedByUserId { get; set; }   // بدل string
    }
}                                            
    
