using Microsoft.AspNetCore.Mvc;
using MedicalRobot.API.Models;
using MedicalRobot.API.Services;
using MedicalRobot.API.Common;

namespace MedicalRobot.API.Controllers
{
    [ApiController]
    [Route("api/nurse")]
    public class NurseController : ControllerBase
    {
        private readonly NurseService _service;

        public NurseController(NurseService service)
        {
            _service = service;
        }

        // ================= GET NURSE PATIENTS =================
        [HttpGet("{nurseId}/patients")]
        public async Task<IActionResult> GetPatients(int nurseId)
        {
            var patients = await _service.GetPatientsForNurse(nurseId);

            return Ok(new ApiResponse<object>(
                patients,
                "Nurse patients retrieved successfully"
            ));
        }

        // ================= ADD VITAL SIGN =================
        [HttpPost("{patientId}/vitals")]
        public async Task<IActionResult> AddVitalSign(int patientId, [FromBody] VitalSign vital)
        {
            if (vital == null)
            {
                return BadRequest(new ApiResponse<string>(
                    "Vital data is required"
                ));
            }

            var result = await _service.AddVitalSign(patientId, vital);

            if (result == null)
            {
                return NotFound(new ApiResponse<string>(
                    "Patient not found"
                ));
            }

            return Ok(new ApiResponse<VitalSign>(
                result,
                "Vital sign added successfully"
            ));
        }
    }
}