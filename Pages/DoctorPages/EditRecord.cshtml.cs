using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.DoctorPages
{
    [Authorize(Roles = "Doctor")]
    public class EditRecordModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public EditRecordModel(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [BindProperty]
        public MedicalRecord Record { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var r = await _db.MedicalRecords.Include(m => m.Doctor).FirstOrDefaultAsync(m => m.Id == id);
            if (r == null) return NotFound();

            var userId = _userManager.GetUserId(User);
            if (r.Doctor?.UserId != userId)
                return Forbid();

            Record = r;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = _userManager.GetUserId(User);
            var existing = await _db.MedicalRecords.Include(m => m.Doctor).FirstOrDefaultAsync(m => m.Id == Record.Id);
            if (existing == null) return NotFound();
            if (existing.Doctor?.UserId != userId) return Forbid();

            // Update editable fields
            existing.Symptoms = Record.Symptoms;
            existing.Diagnosis = Record.Diagnosis;
            existing.TreatmentPlan = Record.TreatmentPlan;
            existing.Medication = Record.Medication;
            existing.DoctorNotes = Record.DoctorNotes;

            await _db.SaveChangesAsync();

            return RedirectToPage("/Admin/ViewPatient", new { id = existing.PatientId });
        }
    }
}
