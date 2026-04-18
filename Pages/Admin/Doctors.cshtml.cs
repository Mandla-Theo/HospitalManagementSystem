using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    [Authorize(Roles = "Administrator,Receptionist,Doctor,")]
    public class DoctorsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DoctorsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Doctor> Doctors { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string StatusFilter { get; set; } = "All";

        public string CurrentRole { get; set; } = "";
        public string CurrentUserId { get; set; } = "";

        public async Task OnGetAsync()
        {
            CurrentUserId = _userManager.GetUserId(User)!;

            if (User.IsInRole("Administrator"))
                CurrentRole = "Administrator";
            else if (User.IsInRole("Receptionist"))
                CurrentRole = "Receptionist";
            else if (User.IsInRole("Doctor"))
                CurrentRole = "Doctor";
            else if (User.IsInRole("Nurse"))
                CurrentRole = "Nurse";

            IQueryable<Doctor> query = _context.Doctors
                .Include(d => d.Department)
                .AsNoTracking();
            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                query = query.Where(d =>
                    (d.FullName ?? "").Contains(SearchTerm) ||
                    (d.Specialty ?? "").Contains(SearchTerm) ||
                    (d.Department != null && d.Department.Name.Contains(SearchTerm)));
            }

            if (!string.IsNullOrWhiteSpace(StatusFilter) && StatusFilter != "All")
            {
                query = query.Where(d => (d.Status ?? "") == StatusFilter);
            }

            Doctors = await query
                .OrderByDescending(d => d.Id)
                .ToListAsync();
        }
    }
}