using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalRobot.API.Data;
using MedicalRobot.API.DTOs;
using MedicalRobot.API.Models;
using MedicalRobot.API.Common;

namespace MedicalRobot.API.Controllers
{
    [ApiController]
    [Route("api/robot")]
    public class RobotController : ControllerBase
    {
        private readonly AppDbContext _db;

        public RobotController(AppDbContext db)
        {
            _db = db;
        }

        // ================= SEND COMMAND =================
        [HttpPost("command")]
        public async Task<IActionResult> SendCommand([FromBody] RobotCommandDto cmd)
        {
            if (cmd == null)
                return BadRequest(new ApiResponse<string>("Invalid request"));

            var doctor = await _db.Users.FindAsync(cmd.DoctorId);
            if (doctor == null)
                return BadRequest(new ApiResponse<string>("Doctor not found"));

            var log = new RobotLog
            {
                DoctorId = cmd.DoctorId,
                PatientId = cmd.PatientId ?? 0,
                Action = cmd.Command,
                Parameters = cmd.Parameters ?? "",
                Status = RobotStatus.Queued,
                Timestamp = DateTime.UtcNow
            };

            _db.RobotLogs.Add(log);
            await _db.SaveChangesAsync();

            // simulate sending
            log.Status = RobotStatus.Sent;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse<object>(
                new
                {
                    logId = log.LogId,
                    status = log.Status.ToString()
                },
                "Command sent successfully"
            ));
        }

        // ================= GET LOGS =================
        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs([FromQuery] int? doctorId, [FromQuery] int? patientId)
        {
            var query = _db.RobotLogs.AsQueryable();

            if (doctorId.HasValue)
                query = query.Where(x => x.DoctorId == doctorId.Value);

            if (patientId.HasValue)
                query = query.Where(x => x.PatientId == patientId.Value);

            var logs = await query
                .OrderByDescending(x => x.Timestamp)
                .Take(200)
                .ToListAsync();

            return Ok(new ApiResponse<object>(
                logs,
                "Logs retrieved successfully"
            ));
        }

        // ================= ROBOT STATUS =================
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            return Ok(new ApiResponse<object>(
                new
                {
                    status = "Online",
                    battery = 90,
                    currentAction = "Idle"
                },
                "Robot status retrieved successfully"
            ));
        }

        // ================= AVAILABLE COMMANDS (🔥 مهم للفرونت) =================
        [HttpGet("commands")]
        public IActionResult GetAvailableCommands()
        {
            var commands = new[]
            {
                "forward",
                "backward",
                "left",
                "right",
                "stop",
                "MoveToRoom"
            };

            return Ok(new ApiResponse<object>(
                commands,
                "Available robot commands"
            ));
        }
    }
}