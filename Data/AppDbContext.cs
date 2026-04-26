using MedicalRobot.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalRobot.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<RobotLog> RobotLogs { get; set; }
        public DbSet<ChatMessages> ChatMessages { get; set; }
        public DbSet<VitalSign> VitalSigns { get; set; }
        public DbSet<NursingReport> NursingReports { get; set; }
        public DbSet<MedicineSchedule> MedicineSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USER
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            // CHAT MESSAGE ENUM
            modelBuilder.Entity<ChatMessages>()
                .Property(c => c.Type)
                .HasConversion<string>();

            // ROBOT LOG ENUM
            modelBuilder.Entity<RobotLog>()
                .Property(r => r.Status)
                .HasConversion<string>();

            // KEYS
            modelBuilder.Entity<ChatMessages>().HasKey(c => c.MessageId);
            modelBuilder.Entity<RobotLog>().HasKey(r => r.LogId);
            modelBuilder.Entity<VitalSign>().HasKey(v => v.VitalSignId);
            modelBuilder.Entity<NursingReport>().HasKey(n => n.NursingReportId);

            // ======================
            // RELATIONS
            // ======================

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Doctor)
                .WithMany(u => u.PatientsAsDoctor)
                .HasForeignKey(p => p.DoctorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Nurse)
                .WithMany(u => u.PatientsAsNurse)
                .HasForeignKey(p => p.NurseId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.User)
                .WithMany(u => u.PatientAccounts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.Doctor)
                .WithMany(u => u.ReportsWritten)
                .HasForeignKey(r => r.DoctorId);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.Patient)
                .WithMany()
                .HasForeignKey(r => r.PatientId);

            // ======================
            // CHAT RELATION FIX (IMPORTANT)
            // ======================

            modelBuilder.Entity<ChatMessages>()
                .HasOne(c => c.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(c => c.SenderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ChatMessages>()
                .HasOne(c => c.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(c => c.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction);

            // INDEXES
            modelBuilder.Entity<ChatMessages>()
                .HasIndex(c => new { c.SenderId, c.ReceiverId });

            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.DoctorId);

            modelBuilder.Entity<Patient>()
                .HasIndex(p => p.NurseId);

            // SEED DATA
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Name = "Dr. Ahmed", Email = "doctor@test.com", PasswordHash = "123", Role = UserRole.Doctor },
                new User { UserId = 2, Name = "Patient One", Email = "patient@test.com", PasswordHash = "123", Role = UserRole.Patient },
                new User { UserId = 3, Name = "Nurse Sara", Email = "nurse@test.com", PasswordHash = "123", Role = UserRole.Nurse }
            );

            modelBuilder.Entity<Patient>().HasData(
                new Patient
                {
                    PatientId = 1,
                    FullName = "Patient One",
                    Age = 30,
                    Gender = "Male",
                    MedicalHistory = "None",
                    RoomNumber = "101",
                    UserId = 2,
                    DoctorId = 1,
                    NurseId = 3
                }
            );
        }
    }
}