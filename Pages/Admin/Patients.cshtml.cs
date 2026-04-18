using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    [Authorize(Roles = "Administrator,Receptionist,Doctor,Nurse")]
    public class PatientsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PatientsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Patient> Patients { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string StatusFilter { get; set; } = "All";

        public string CurrentRole { get; set; } = "";
        public string CurrentUserId { get; set; } = "";

        // Modal
        public bool ShowModal { get; set; } = false;
        public int NewPatientId { get; set; }

        public async Task OnGetAsync()
        {
            CurrentUserId = _userManager.GetUserId(User)!;

            // ---------------- ROLE DETECTION ----------------
            if (User.IsInRole("Administrator"))
                CurrentRole = "Administrator";
            else if (User.IsInRole("Receptionist"))
                CurrentRole = "Receptionist";
            else if (User.IsInRole("Doctor"))
                CurrentRole = "Doctor";
            else if (User.IsInRole("Nurse"))
                CurrentRole = "Nurse";

            // ---------------- MODAL HANDLING ----------------
            if (TempData.ContainsKey("NewPatientId"))
            {
                ShowModal = true;
                NewPatientId = TempData["NewPatientId"] is int id ? id : 0;
                TempData.Keep("NewPatientId");
            }

            // ---------------- BASE QUERY ----------------
            IQueryable<Patient> query = _context.Patients
                                                .Include(p => p.Doctor);

            // ---------------- DOCTOR FILTER (FIXED PROPERLY) ----------------
            if (CurrentRole == "Doctor")
            {
                // Get doctor record linked to logged-in user
                var doctor = await _context.Doctors
                    .FirstOrDefaultAsync(d => d.UserId == CurrentUserId);

                if (doctor != null)
                {
                    query = query.Where(p => p.AssignedDoctorId == doctor.Id);
                }
                else
                {
                    // No doctor profile → show nothing (safe fallback)
                    query = query.Where(p => false);
                }
            }

            // ---------------- SEARCH ----------------
            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                query = query.Where(p =>
                    (p.FullName ?? "").Contains(SearchString) ||
                    (p.Condition ?? "").Contains(SearchString));
            }

            // ---------------- STATUS FILTER ----------------
            if (!string.IsNullOrWhiteSpace(StatusFilter) && StatusFilter != "All")
            {
                query = query.Where(p => (p.PatientStatus ?? "") == StatusFilter);
            }

            // ---------------- FINAL LIST ----------------
            Patients = await query
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }
    }
}