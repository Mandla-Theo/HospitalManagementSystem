using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    [Authorize(Roles = "Administrator,Receptionist,Doctor,Nurse")]
    public class AppointmentsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AppointmentsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Appointment> Appointments { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? DoctorFilter { get; set; }  // changed from string to int

        [BindProperty(SupportsGet = true)]
        public int? DepartmentFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? StatusFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? DateFilter { get; set; }

        public SelectList? Doctors { get; set; }
        public SelectList? Departments { get; set; }

        public int TotalAppointments { get; set; }
        public int ConfirmedAppointments { get; set; }
        public int InProgressAppointments { get; set; }
        public int CancelledAppointments { get; set; }

        public string CurrentRole { get; set; } = string.Empty;
        public int? CurrentDoctorId { get; set; }  // changed from string to int?

        public async Task OnGetAsync()
        {
            var identityUserId = _userManager.GetUserId(User)!;

            if (User.IsInRole("Administrator"))
                CurrentRole = "Administrator";
            else if (User.IsInRole("Receptionist"))
                CurrentRole = "Receptionist";
            else if (User.IsInRole("Doctor"))
                CurrentRole = "Doctor";

            // If logged-in user is a Doctor, find their Doctor record by email
            if (CurrentRole == "Doctor")
            {
                var identityUser = await _userManager.GetUserAsync(User);
                if (identityUser != null)
                {
                    var doctorRecord = await _context.Doctors
                        .FirstOrDefaultAsync(d => d.Email == identityUser.Email);

                    CurrentDoctorId = doctorRecord?.Id;
                }
            }

            IQueryable<Appointment> query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Include(a => a.Department);

            // Doctors only see their own appointments
            if (CurrentRole == "Doctor" && CurrentDoctorId.HasValue)
                query = query.Where(a => a.DoctorId == CurrentDoctorId.Value);

            // Apply filters
            if (DoctorFilter.HasValue)
                query = query.Where(a => a.DoctorId == DoctorFilter.Value);

            if (DepartmentFilter.HasValue)
                query = query.Where(a => a.DepartmentId == DepartmentFilter.Value);

            if (!string.IsNullOrEmpty(StatusFilter))
            {
                if (Enum.TryParse<AppointmentStatus>(StatusFilter, out var status))
                    query = query.Where(a => a.Status == status);
            }

            if (DateFilter.HasValue)
                query = query.Where(a => a.AppointmentDate.Date == DateFilter.Value.Date);

            Appointments = await query
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .ToListAsync();

            // Dashboard summary
            TotalAppointments = Appointments.Count;
            ConfirmedAppointments = Appointments.Count(a => a.Status == AppointmentStatus.Confirmed);
            InProgressAppointments = Appointments.Count(a => a.Status == AppointmentStatus.InProgress);
            CancelledAppointments = Appointments.Count(a => a.Status == AppointmentStatus.Cancelled);

            // Populate dropdowns
            if (CurrentRole != "Doctor")
                Doctors = new SelectList(await _context.Doctors.ToListAsync(), "Id", "FullName");

            Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name");
        }
    }
}