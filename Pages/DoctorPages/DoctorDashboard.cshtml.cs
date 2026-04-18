using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HospitalManagementSystem.Pages.DoctorPages
{
    [Authorize(Roles = "Doctor")]
    public class DoctorDashboardModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public DoctorDashboardModel(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ---------------- DOCTOR INFO ----------------
        public int DoctorId { get; private set; }
        public string DoctorFullName { get; private set; } = string.Empty;
        public string DoctorDepartment { get; private set; } = string.Empty;

        // ---------------- APPOINTMENTS ----------------
        public string AppointmentsJson { get; private set; } = "[]";
        public int AppointmentsCount { get; private set; }
        public List<AppointmentDto> AppointmentsList { get; private set; } = new();

        // ---------------- MEDICAL RECORD (NEW) ----------------
        [BindProperty]
        public MedicalRecord Record { get; set; } = new();

        // ---------------- TIME FORMAT ----------------
        private static string FormatTime(System.TimeSpan t)
        {
            var h = t.Hours.ToString().PadLeft(2, '0');
            var m = t.Minutes.ToString().PadLeft(2, '0');
            return h + ":" + m;
        }

        // ---------------- GET DASHBOARD ----------------
        public async Task<IActionResult> OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);

            var doctor = await _db.Doctors
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                return RedirectToPage("/Index");

            DoctorId = doctor.Id;
            DoctorFullName = doctor.FullName;
            DoctorDepartment = doctor.Department?.Name ?? doctor.Specialty;

            var today = DateTime.Today;

            var appointments = await _db.Appointments
                .Where(a => a.DoctorId == doctor.Id
                         && a.AppointmentDate.Date == today)
                .Include(a => a.Patient)
                .Include(a => a.Department)
                .OrderBy(a => a.AppointmentTime)
                .ToListAsync();

            var dtos = appointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                PatientId = a.PatientId,
                PatientName = a.Patient?.FullName ?? "Unknown",
                Department = a.Department?.Name ?? DoctorDepartment,
                Time = a.AppointmentTime.HasValue
                        ? FormatTime(a.AppointmentTime.Value)
                        : "--:--",
                Duration = a.Duration + " mins",
                Type = a.Type,
                Status = a.Status.ToString()
            }).ToList();

            var jsonOptions = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            };

            AppointmentsList = dtos;
            AppointmentsCount = dtos.Count;
            AppointmentsJson = JsonSerializer.Serialize(dtos, jsonOptions);

            return Page();
        }



        // ---------------- DTO ----------------
        public class AppointmentDto
        {
            public int Id { get; set; }
            public int PatientId { get; set; }
            public string PatientName { get; set; } = "";
            public string Department { get; set; } = "";
            public string Time { get; set; } = "";
            public string Duration { get; set; } = "";
            public string Type { get; set; } = "";
            public string Status { get; set; } = "";
        }

        // ---------------- SAVE MEDICAL RECORD ----------------
        public async Task<IActionResult> OnPostCreateRecordAsync()
        {
            var userId = _userManager.GetUserId(User);

            var doctor = await _db.Doctors
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null)
                return Unauthorized();

            // Ensure patient exists
            var patient = await _db.Patients.FindAsync(Record.PatientId);
            if (patient == null)
                return BadRequest();

            // If appointment id provided, validate it belongs to the doctor and patient
            if (Record.AppointmentId.HasValue)
            {
                var appt = await _db.Appointments.FindAsync(Record.AppointmentId.Value);
                if (appt == null || appt.DoctorId != doctor.Id || appt.PatientId != Record.PatientId)
                {
                    return BadRequest();
                }
            }

            Record.DoctorId = doctor.Id;
            Record.CreatedAt = DateTime.Now;

            _db.MedicalRecords.Add(Record);
            await _db.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}