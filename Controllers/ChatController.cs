using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalRobot.API.Data;
using MedicalRobot.API.DTOs;
using MedicalRobot.API.Models;
using MedicalRobot.API.Common;
// test change

namespace MedicalRobot.API.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ChatController(AppDbContext db)
        {
            _db = db;
        }

        // ===================== GET CHAT HISTORY =====================
        [HttpGet("history/{userA:int}/{userB:int}")]
        public async Task<IActionResult> GetHistory(
            int userA,
            int userB,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            var query = _db.ChatMessages
                .Where(m =>
                    (m.SenderId == userA && m.ReceiverId == userB) ||
                    (m.SenderId == userB && m.ReceiverId == userA))
                .OrderByDescending(m => m.SentAt);

            var total = await query.CountAsync();

            var messages = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .OrderBy(m => m.SentAt)
                .Select(m => new ChatMessageDto
                {
                    SenderId = m.SenderId,
                    ReceiverId = m.ReceiverId,
                    Type = m.Type.ToString(),
                    Content = m.ContentPath,
                    SentAt = m.SentAt
                })
                .ToListAsync();

            return Ok(new ApiResponse<object>(new
            {
                total,
                page,
                pageSize,
                messages
            }));
        }

        // ===================== SEND MESSAGE (OPTIONAL API) =====================
        // مفيش SignalR هنا لأن الإرسال الأساسي في ChatHub
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {
            if (!Enum.TryParse<MessageType>(dto.Type, true, out var type))
            {
                return BadRequest(new ApiResponse<string>("Invalid message type"));
            }

            var msg = new ChatMessages
            {
                SenderId = dto.SenderId,
                ReceiverId = dto.ReceiverId,
                Type = type,
                ContentPath = dto.ContentUrl,
                SentAt = DateTime.UtcNow,
                IsRead = false
            };

            _db.ChatMessages.Add(msg);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse<object>(new
            {
                msg.MessageId,
                msg.SenderId,
                msg.ReceiverId,
                Type = msg.Type.ToString(),
                msg.ContentPath,
                msg.SentAt,
                msg.IsRead
            }, "Message saved successfully"));
        }

        // ===================== GET USER CHAT =====================
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetUserChat(int userId)
        {
            var messages = await _db.ChatMessages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .OrderBy(m => m.SentAt)
                .Select(m => new ChatMessageDto
                {
                    SenderId = m.SenderId,
                    ReceiverId = m.ReceiverId,
                    Type = m.Type.ToString(),
                    Content = m.ContentPath,
                    SentAt = m.SentAt
                })
                .ToListAsync();

            return Ok(new ApiResponse<object>(messages, "User chat retrieved successfully"));
        }

        // ===================== MARK AS READ =====================
        [HttpPost("mark-as-read")]
        public async Task<IActionResult> MarkAsRead([FromBody] int[] messageIds)
        {
            var messages = await _db.ChatMessages
                .Where(m => messageIds.Contains(m.MessageId))
                .ToListAsync();

            if (!messages.Any())
            {
                return NotFound(new ApiResponse<string>("No messages found"));
            }

            messages.ForEach(m => m.IsRead = true);

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse<object>(null, "Messages marked as read"));
        }
    }
}