using HospitalManagementSystem.Models;
using HospitalManagementSystem.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    [Authorize(Roles = "Administrator,Receptionist")]
    public class AddAppointmentModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public AddAppointmentModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public int? PatientId { get; set; }

        [BindProperty]
        public Appointment Appointment { get; set; } = new Appointment();

        public List<Patient> Patients { get; set; } = new();
        public List<Department> Departments { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? patientId)
        {
            Appointment = new Appointment();

            Patients = await _context.Patients
                .OrderBy(p => p.FullName)
                .ToListAsync();

            Departments = await _context.Departments
                .OrderBy(d => d.Name)
                .ToListAsync();

            if (patientId.HasValue)
                Appointment.PatientId = patientId.Value;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Reload dropdowns in case of validation error
            Patients = await _context.Patients
                .OrderBy(p => p.FullName)
                .ToListAsync();

            Departments = await _context.Departments
                .OrderBy(d => d.Name)
                .ToListAsync();

            if (!ModelState.IsValid)
                return Page();

            // 1️⃣ Ensure the selected doctor exists and is linked to an Identity user
            var doctorExists = await _context.Doctors
                .AnyAsync(d => d.Id == Appointment.DoctorId && d.UserId != null);

            if (!doctorExists)
            {
                ModelState.AddModelError("", "Selected doctor is not linked to a user account.");
                return Page();
            }

            // 2️⃣ Prevent double booking for this doctor at the same date/time
            var exists = await _context.Appointments
                .Where(a => a.DoctorId == Appointment.DoctorId
                         && a.AppointmentDate.Date == Appointment.AppointmentDate.Date
                         && a.AppointmentTime == Appointment.AppointmentTime)
                .AnyAsync();

            if (exists)
            {
                ModelState.AddModelError("", "Doctor already has an appointment at this time.");
                return Page();
            }

            // 3️⃣ Optional: Ensure the appointment is assigned to a department
            if (Appointment.DepartmentId == 0)
            {
                ModelState.AddModelError("", "Please select a department.");
                return Page();
            }

            // 4️⃣ Save the appointment
            _context.Appointments.Add(Appointment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Appointment booked successfully!";

            return RedirectToPage("/Admin/Appointments");
        }

        // AJAX: Load doctors by department — fixed to use _context.Doctors
        public async Task<JsonResult> OnGetDoctorsAsync(int departmentId)
        {
            // Only return doctors that are linked to an Identity user (UserId != null)
            var doctors = await _context.Doctors
                .Where(d => d.DepartmentId == departmentId && d.UserId != null)
                .OrderBy(d => d.FullName)
                .Select(d => new
                {
                    id = d.Id,
                    name = d.FullName
                })
                .ToListAsync();

            return new JsonResult(doctors);
        }

        // AJAX: Load doctor appointments for calendar
        public async Task<JsonResult> OnGetDoctorAppointmentsAsync(int doctorId)
        {
            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .Select(a => new
                {
                    start = a.AppointmentDate.ToString("yyyy-MM-dd")
                             + "T" + a.AppointmentTime
                })
                .ToListAsync();

            return new JsonResult(appointments);
        }
    }
}