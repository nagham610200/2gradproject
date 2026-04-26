namespace MedicalRobot.API.Models
{
    public enum UserRole
    {
        Admin,
        Doctor,
        Nurse,
        Patient
    }

    public enum MessageType
    {
        Text,
        Image,
        Voice
    }

    public enum RobotStatus
    {
        Queued,
        Sent,
        Completed,
        Failed
    }
}
