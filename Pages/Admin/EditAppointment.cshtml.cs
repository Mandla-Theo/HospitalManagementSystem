using HospitalManagementSystem.Models;
using HospitalManagementSystem.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    [Authorize(Roles = "Administrator,Receptionist,Doctor,Nurse")]
    public class EditAppointmentModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditAppointmentModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = new Appointment();

        public List<Patient> Patients { get; set; } = new();
        public SelectList? Departments { get; set; }
        public SelectList? Doctors { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var appt = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appt == null)
                return NotFound();

            Appointment = appt;

            Patients = await _context.Patients.OrderBy(p => p.FullName).ToListAsync();
            Departments = new SelectList(await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", Appointment.DepartmentId);
            Doctors = new SelectList(await _context.Doctors.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName", Appointment.DoctorId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Patients = await _context.Patients.OrderBy(p => p.FullName).ToListAsync();
                Departments = new SelectList(await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", Appointment.DepartmentId);
                Doctors = new SelectList(await _context.Doctors.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName", Appointment.DoctorId);
                return Page();
            }

            // Validate doctor is linked to ApplicationUser
            var doctorExists = await _context.Doctors.AnyAsync(d => d.Id == Appointment.DoctorId && d.UserId != null);
            if (!doctorExists)
            {
                ModelState.AddModelError(string.Empty, "Selected doctor is not linked to a user account.");
                Patients = await _context.Patients.OrderBy(p => p.FullName).ToListAsync();
                Departments = new SelectList(await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", Appointment.DepartmentId);
                Doctors = new SelectList(await _context.Doctors.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName", Appointment.DoctorId);
                return Page();
            }

            // Prevent double booking (exclude current appointment id)
            var exists = await _context.Appointments
                .Where(a => a.Id != Appointment.Id && a.DoctorId == Appointment.DoctorId
                         && a.AppointmentDate.Date == Appointment.AppointmentDate.Date
                         && a.AppointmentTime == Appointment.AppointmentTime)
                .AnyAsync();

            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Doctor already has an appointment at this time.");
                Patients = await _context.Patients.OrderBy(p => p.FullName).ToListAsync();
                Departments = new SelectList(await _context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", Appointment.DepartmentId);
                Doctors = new SelectList(await _context.Doctors.OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName", Appointment.DoctorId);
                return Page();
            }

            var existing = await _context.Appointments.FindAsync(Appointment.Id);
            if (existing == null) return NotFound();

            existing.PatientId = Appointment.PatientId;
            existing.DoctorId = Appointment.DoctorId;
            existing.DepartmentId = Appointment.DepartmentId;
            existing.AppointmentDate = Appointment.AppointmentDate;
            existing.AppointmentTime = Appointment.AppointmentTime;
            existing.Reason = Appointment.Reason;
            existing.Type = Appointment.Type;
            existing.Duration = Appointment.Duration;
            existing.Notes = Appointment.Notes;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Appointment updated successfully.";

            return RedirectToPage("/Admin/Appointments");
        }
    }
}
