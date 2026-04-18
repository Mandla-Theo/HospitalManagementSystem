using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    [Authorize(Roles = "Administrator,Doctor,Receptionist,Nurse")]
    public class EditDoctorModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditDoctorModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Doctor Doctor { get; set; } = new();

        public SelectList Departments { get; set; } = new(Enumerable.Empty<object>());

        public SelectList Specialties { get; set; } = new(Enumerable.Empty<object>());

        private List<string> SpecialtyList = new()
        {
            "Cardiology",
            "Neurology",
            "Orthopedics",
            "Pediatrics",
            "Dermatology",
            "Radiology",
            "General Surgery",
            "Psychiatry"
        };

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doctor == null)
            {
                return NotFound();
            }

            Doctor = doctor;

            Departments = new SelectList(
                await _context.Departments.ToListAsync(),
                "Id",
                "Name",
                Doctor.Department
            );

            Specialties = new SelectList(SpecialtyList, Doctor.Specialty);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Departments = new SelectList(
                    await _context.Departments.ToListAsync(),
                    "Id",
                    "Name"
                );

                Specialties = new SelectList(SpecialtyList);

                return Page();
            }

            var doctorToUpdate = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == Doctor.Id);

            if (doctorToUpdate == null)
            {
                return NotFound();
            }

            doctorToUpdate.FullName = Doctor.FullName;
            doctorToUpdate.Specialty = Doctor.Specialty;
            doctorToUpdate.Experience = Doctor.Experience;
            doctorToUpdate.Department = Doctor.Department;
            doctorToUpdate.AvailableDays = Doctor.AvailableDays;
            doctorToUpdate.AvailableTime = Doctor.AvailableTime;
            doctorToUpdate.Status = Doctor.Status;

            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Doctors");
        }
    }
}