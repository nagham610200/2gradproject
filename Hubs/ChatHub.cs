using Microsoft.AspNetCore.SignalR;
using MedicalRobot.API.Data;
using MedicalRobot.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalRobot.API.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDbContext _db;

        public ChatHub(AppDbContext db)
        {
            _db = db;
        }

        // ================= ROOM =================
        private string GetRoom(int a, int b)
            => a < b ? $"room_{a}_{b}" : $"room_{b}_{a}";

        // ================= JOIN ROOM =================
        public async Task JoinRoom(int userA, int userB)
        {
            var room = GetRoom(userA, userB);
            await Groups.AddToGroupAsync(Context.ConnectionId, room);
        }

        // ================= SEND MESSAGE =================
        public async Task SendMessage(int senderId, int receiverId, string type, string content)
        {
            if (!Enum.TryParse<MessageType>(type, true, out var messageType))
                return;

            var msg = new ChatMessages
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Type = messageType,
                ContentPath = content,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            _db.ChatMessages.Add(msg);
            await _db.SaveChangesAsync();

            var room = GetRoom(senderId, receiverId);

            await Clients.Group(room).SendAsync("ReceiveMessage", new
            {
                msg.MessageId,
                msg.SenderId,
                msg.ReceiverId,
                Type = msg.Type.ToString(),
                msg.ContentPath,
                msg.SentAt,
                msg.IsRead
            });
        }

        // ================= TYPING =================
        public async Task Typing(int senderId, int receiverId)
        {
            var room = GetRoom(senderId, receiverId);

            await Clients.Group(room)
                .SendAsync("UserTyping", senderId);
        }

        // ================= MESSAGE SEEN =================
        public async Task MessageSeen(int messageId, int senderId, int receiverId)
        {
            var msg = await _db.ChatMessages
                .FirstOrDefaultAsync(x => x.MessageId == messageId);

            if (msg != null)
            {
                msg.IsRead = true;
                await _db.SaveChangesAsync();
            }

            var room = GetRoom(senderId, receiverId);

            await Clients.Group(room)
                .SendAsync("MessageSeen", messageId);
        }

        // ================= ONLINE / OFFLINE =================
        public override async Task OnConnectedAsync()
        {
            await Clients.All.SendAsync("UserStatusChanged", Context.ConnectionId, "Online");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await Clients.All.SendAsync("UserStatusChanged", Context.ConnectionId, "Offline");
            await base.OnDisconnectedAsync(exception);
        }
    }
}