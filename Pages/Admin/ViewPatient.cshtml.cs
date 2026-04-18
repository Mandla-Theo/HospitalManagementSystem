using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    public class ViewPatientModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly Microsoft.AspNetCore.Identity.UserManager<HospitalManagementSystem.Models.ApplicationUser> _userManager;

        public ViewPatientModel(ApplicationDbContext context, Microsoft.AspNetCore.Identity.UserManager<HospitalManagementSystem.Models.ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Patient? Patient { get; set; }

        public List<MedicalRecord> MedicalRecords { get; set; } = new();

        public string? CurrentUserId { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Patient == null)
                return NotFound();

            MedicalRecords = await _context.MedicalRecords
                .Where(m => m.PatientId == id)
                .Include(m => m.Doctor)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            CurrentUserId = _userManager.GetUserId(User);

            return Page();
        }
    }
}