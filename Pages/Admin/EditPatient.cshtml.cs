using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    public class EditPatientModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditPatientModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Patient Patient { get; set; } = new();

        // GET: Load patient details for editing
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Patient? patientFromDb = await _context.Patients.FindAsync(id);

            if (patientFromDb == null)
            {
                return NotFound();
            }

            Patient = patientFromDb;
            return Page();
        }

        // POST: Save updates to patient
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var patientInDb = await _context.Patients.FindAsync(Patient.Id);
            if (patientInDb == null)
            {
                return NotFound();
            }

            // ================= UPDATE BASIC PATIENT INFO =================
            patientInDb.FullName = Patient.FullName;
            patientInDb.DateOfBirth = Patient.DateOfBirth;
            patientInDb.Gender = Patient.Gender;
            patientInDb.Condition = Patient.Condition;
            patientInDb.Room = Patient.Room;
            patientInDb.LastVisit = Patient.LastVisit;
            patientInDb.PatientStatus = Patient.PatientStatus;

            // ================= UPDATE DOCTOR / NURSE MEDICAL INFO =================
            // These fields should only be editable by Doctor or Nurse roles
            if (User.IsInRole("Doctor") || User.IsInRole("Nurse"))
            {
                patientInDb.Symptoms = Patient.Symptoms;
                patientInDb.Diagnosis = Patient.Diagnosis;
                patientInDb.TreatmentPlan = Patient.TreatmentPlan;
                patientInDb.Medication = Patient.Medication;
                patientInDb.DoctorNotes = Patient.DoctorNotes;

                patientInDb.BloodPressure = Patient.BloodPressure;
                patientInDb.HeartRate = Patient.HeartRate;
                patientInDb.Temperature = Patient.Temperature;
                patientInDb.OxygenLevel = Patient.OxygenLevel;
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Patients");
        }
    }
}