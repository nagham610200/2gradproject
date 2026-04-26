using Microsoft.AspNetCore.Mvc;
using MedicalRobot.API.DTOs;
using MedicalRobot.API.Common;

namespace MedicalRobot.API.Controllers
{
    [ApiController]
    [Route("api/doctor/ai")]
    public class DoctorAIController : ControllerBase
    {
        [HttpPost("predict")]
        public IActionResult PredictDisease([FromBody] PredictDiseaseDto dto)
        {
            if (dto == null || dto.Symptoms == null || !dto.Symptoms.Any())
            {
                return BadRequest(new ApiResponse<string>(
                    "Symptoms are required"
                ));
            }

            string disease;
            double confidence;

            var symptoms = dto.Symptoms.Select(s => s.ToLower()).ToList();

            if (symptoms.Contains("fever") && symptoms.Contains("cough"))
            {
                disease = "Flu";
                confidence = 85;
            }
            else if (symptoms.Contains("chest pain"))
            {
                disease = "Heart problem";
                confidence = 90;
            }
            else
            {
                disease = "Unknown";
                confidence = 50;
            }

            var result = new PredictDiseaseResultDto
            {
                PredictedDisease = disease,
                Confidence = confidence
            };

            return Ok(new ApiResponse<PredictDiseaseResultDto>(
                result,
                "Prediction completed successfully"
            ));
        }
    }
}