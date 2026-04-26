using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalRobot.API.Data;
using MedicalRobot.API.Models;
using MedicalRobot.API.DTOs;
using MedicalRobot.API.Common;

namespace MedicalRobot.API.Controllers
{
    [ApiController]
    [Route("api/nurse/medicine")]
    public class MedicineScheduleController : ControllerBase
    {
        private readonly AppDbContext _db;

        public MedicineScheduleController(AppDbContext db)
        {
            _db = db;
        }

        // ================= GET MEDICINE SCHEDULE =================
        [HttpGet("{patientId:int}")]
        public async Task<IActionResult> GetSchedule(int patientId)
        {
            var schedules = await _db.MedicineSchedules
                .Where(m => m.PatientId == patientId)
                .OrderBy(m => m.ScheduledTime)
                .Select(m => new
                {
                    m.Id,
                    m.PatientId,
                    m.NurseId,
                    m.MedicineName,
                    m.Dose,
                    m.ScheduledTime,
                    m.IsGiven,
                    m.GivenAt
                })
                .ToListAsync();

            return Ok(new ApiResponse<object>(
                schedules,
                "Medicine schedule retrieved successfully"
            ));
        }

        // ================= ADD MEDICINE =================
        [HttpPost]
        public async Task<IActionResult> AddMedicine([FromBody] MedicineScheduleDto dto)
        {
            var schedule = new MedicineSchedule
            {
                PatientId = dto.PatientId,
                NurseId = dto.NurseId,
                MedicineName = dto.MedicineName,
                Dose = dto.Dose,
                ScheduledTime = dto.ScheduledTime,
                IsGiven = false,
                GivenAt = null
            };

            _db.MedicineSchedules.Add(schedule);
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse<MedicineSchedule>(
                schedule,
                "Medicine added successfully"
            ));
        }

        // ================= MARK AS GIVEN =================
        [HttpPost("mark-given/{id:int}")]
        public async Task<IActionResult> MarkGiven(int id)
        {
            var schedule = await _db.MedicineSchedules
                .FirstOrDefaultAsync(x => x.Id == id);

            if (schedule == null)
            {
                return NotFound(new ApiResponse<string>(
                    "Medicine schedule not found"
                ));
            }

            schedule.IsGiven = true;
            schedule.GivenAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Ok(new ApiResponse<MedicineSchedule>(
                schedule,
                "Medicine marked as given"
            ));
        }
    }
}