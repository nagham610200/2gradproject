using System;

namespace MedicalRobot.API.Models
{
    public class ChatMessages
    {
        public int MessageId { get; set; }

        public int SenderId { get; set; }
        public int ReceiverId { get; set; }

        public MessageType Type { get; set; } = MessageType.Text;

        public string ContentPath { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;

        public User? Sender { get; set; }
        public User? Receiver { get; set; }
    }
}