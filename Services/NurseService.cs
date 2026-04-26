using Microsoft.EntityFrameworkCore;
using MedicalRobot.API.Data;
using MedicalRobot.API.Models;

namespace MedicalRobot.API.Services
{
    public class NurseService
    {
        private readonly AppDbContext _db;

        public NurseService(AppDbContext db)
        {
            _db = db;
        }

        // Get all patients assigned to a nurse
        public async Task<List<Patient>> GetPatientsForNurse(int nurseId)
        {
            return await _db.Patients
                .Where(p => p.NurseId == nurseId)
                .ToListAsync();
        }

        // Update a patient's vital signs
        public async Task<VitalSign?> AddVitalSign(int patientId, VitalSign vital)
        {
            var patient = await _db.Patients.FindAsync(patientId);
            if (patient == null) return null;

            vital.PatientId = patientId;
            vital.RecordedAt = DateTime.UtcNow;
            _db.VitalSigns.Add(vital);
            await _db.SaveChangesAsync();

            return vital;
        }
    }
}
