namespace MedicalRobot.API.DTOs
{
    public class VitalSignDto
    {
        public double Temperature { get; set; }
        public int HeartRate { get; set; }
        public string BloodPressure { get; set; }
        public int OxygenSaturation { get; set; }
    }
}
