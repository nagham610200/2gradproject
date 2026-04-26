using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalRobot.API.Data;
using MedicalRobot.API.Common;

namespace MedicalRobot.API.Controllers
{
    [ApiController]
    [Route("api/patient")]
    public class PatientController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PatientController(AppDbContext db)
        {
            _db = db;
        }

        // ================= GET REPORTS =================
        [HttpGet("reports")]
        public async Task<IActionResult> GetMyReports([FromQuery] int patientId)
        {
            var reports = await _db.Reports
                .Where(r => r.PatientId == patientId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(new ApiResponse<object>(
                reports,
                "Reports retrieved successfully"
            ));
        }

        // ================= GET MEDICINE =================
        [HttpGet("medicine")]
        public async Task<IActionResult> GetMyMedicine([FromQuery] int patientId)
        {
            var medicine = await _db.MedicineSchedules
                .Where(m => m.PatientId == patientId)
                .OrderBy(m => m.ScheduledTime)
                .ToListAsync();

            return Ok(new ApiResponse<object>(
                medicine,
                "Medicine retrieved successfully"
            ));
        }

        // ================= GET CHAT =================
        [HttpGet("chat")]
        public async Task<IActionResult> GetMyChat([FromQuery] int patientId)
        {
            var chat = await _db.ChatMessages
                .Where(c => c.SenderId == patientId || c.ReceiverId == patientId)
                .OrderBy(c => c.SentAt)
                .ToListAsync();

            return Ok(new ApiResponse<object>(
                chat,
                "Chat retrieved successfully"
            ));
        }

        // ================= GET VITALS (مهم للفرونت) =================
        [HttpGet("{id}/vitals")]
        public async Task<IActionResult> GetVitals(int id)
        {
            var vitals = await _db.VitalSigns
                .Where(v => v.PatientId == id)
                .OrderByDescending(v => v.RecordedAt)
                .ToListAsync();

            return Ok(new ApiResponse<object>(
                vitals,
                "Vitals retrieved successfully"
            ));
        }
    }
}