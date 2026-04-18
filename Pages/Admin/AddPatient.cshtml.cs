using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    [Authorize(Roles = "Administrator,Receptionist")]
    public class AddPatientModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public AddPatientModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Patient Patient { get; set; } = new Patient();

        public int? NewPatientId { get; set; }

        // Added: departments list for dropdown
        public IList<Department> Departments { get; set; } = new List<Department>();

        public List<string> Genders { get; set; } = new List<string> { "Male", "Female", "Other" };
        public List<string> Statuses { get; set; } = new List<string> { "Active", "Admitted", "Discharged" };

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            Departments = await _context.Departments
                .OrderBy(d => d.Name)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validate department selection
            if (Patient.DepartmentId == null || Patient.DepartmentId == 0)
            {
                ModelState.AddModelError("Patient.DepartmentId", "Please select a department.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return Page();
            }

            _context.Patients.Add(Patient);
            await _context.SaveChangesAsync();

            TempData["NewPatientId"] = Patient.Id;

            return Page();
        }
    }
}