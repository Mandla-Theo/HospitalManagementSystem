using Microsoft.AspNetCore.Identity;
using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    public class AddDoctorModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AddDoctorModel(ApplicationDbContext context,
              UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;


        }

        [BindProperty]
        public Doctor Doctor { get; set; } = new Doctor();

        public IList<string> Specialties { get; set; } = new List<string>();

        public IList<Department> Departments { get; set; } = new List<Department>();

        public async Task OnGetAsync()
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            // Load departments from database
            Departments = await _context.Departments
                .OrderBy(d => d.Name)
                .ToListAsync();

            // Predefined specialties
            Specialties = new List<string>
            {
                // Cardiology
    "Interventional Cardiology",
    "Pediatric Cardiology",
    "Cardiac Electrophysiology",
    "Heart Failure Cardiology",
    "Preventive Cardiology",

    // Neurology
    "Stroke Neurology",
    "Epilepsy",
    "Neurocritical Care",
    "Clinical Neurophysiology",
    "Pediatric Neurology",

    // Orthopedics
    "Sports Medicine",
    "Joint Replacement",
    "Spine Surgery",
    "Orthopedic Trauma",
    "Pediatric Orthopedics",

    // Pediatrics
    "Neonatology",
    "Pediatric Cardiology",
    "Pediatric Neurology",
    "Pediatric Oncology",
    "Pediatric Endocrinology",

    // Dermatology
    "Cosmetic Dermatology",
    "Dermatopathology",
    "Pediatric Dermatology",
    "Mohs Surgery",
    "Immunodermatology",

    // Radiology
    "Diagnostic Radiology",
    "Interventional Radiology",
    "Neuroradiology",
    "Musculoskeletal Radiology",
    "Pediatric Radiology",

    // General Surgery
    "Laparoscopic Surgery",
    "Colorectal Surgery",
    "Hepatobiliary Surgery",
    "Breast Surgery",
    "Trauma Surgery",

    // Psychiatry
    "Child and Adolescent Psychiatry",
    "Forensic Psychiatry",
    "Addiction Psychiatry",
    "Geriatric Psychiatry",
    "Consultation-Liaison Psychiatry",

    // Gynecology & Obstetrics
    "Gynecologic Oncology",
    "Reproductive Endocrinology",
    "Urogynecology",
    "Maternal-Fetal Medicine",
    "High Risk Pregnancy",

    // Oncology
    "Medical Oncology",
    "Radiation Oncology",
    "Surgical Oncology",
    "Pediatric Oncology",
    "Hematologic Oncology",
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Doctor.DepartmentId == 0)
            {
                ModelState.AddModelError("Doctor.DepartmentId", "Please select a department.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDataAsync();
                return Page();
            }

            // Defaults
            if (string.IsNullOrEmpty(Doctor.Status))
                Doctor.Status = "Available";

            if (Doctor.ConsultationFee < 0)
                Doctor.ConsultationFee = 0;

            if (string.IsNullOrEmpty(Doctor.RoomNumber))
                Doctor.RoomNumber = "N/A";

            try
            {
                if (string.IsNullOrWhiteSpace(Doctor.Email))
                {
                    ModelState.AddModelError("Doctor.Email", "Please provide an email for the doctor.");
                    await LoadDataAsync();
                    return Page();
                }

                // Check if an Identity user already exists with this email
                var existingUser = await _userManager.FindByEmailAsync(Doctor.Email);

                if (existingUser != null)
                {
                    // Ensure the user has the Doctor role
                    if (!await _userManager.IsInRoleAsync(existingUser, "Doctor"))
                    {
                        if (!await _roleManager.RoleExistsAsync("Doctor"))
                            await _roleManager.CreateAsync(new IdentityRole("Doctor"));

                        await _userManager.AddToRoleAsync(existingUser, "Doctor");
                    }

                    Doctor.UserId = existingUser.Id;

                    // If a doctor profile already exists for this email, update it; otherwise create new
                    var existingDoctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Email == Doctor.Email);
                    if (existingDoctor != null)
                    {
                        existingDoctor.FullName = Doctor.FullName;
                        existingDoctor.Specialty = Doctor.Specialty;
                        existingDoctor.DepartmentId = Doctor.DepartmentId;
                        existingDoctor.PhoneNumber = Doctor.PhoneNumber;
                        existingDoctor.Status = Doctor.Status ?? existingDoctor.Status;
                        existingDoctor.UserId = Doctor.UserId;
                        // save changes below
                    }
                    else
                    {
                        _context.Doctors.Add(Doctor);
                    }

                    await _context.SaveChangesAsync();
                    return RedirectToPage("/Admin/Doctors");
                }

                // No existing Identity user — create one
                var user = new ApplicationUser
                {
                    UserName = Doctor.Email,
                    Email = Doctor.Email,
                    PhoneNumber = Doctor.PhoneNumber,
                    FullName = Doctor.FullName,
                    RoleType = "Doctor",
                    CreatedAt = DateTime.Now
                };

                var password = "Doctor@123"; // consider generating a stronger/random password and emailing reset link

                var result = await _userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }

                    await LoadDataAsync();
                    return Page();
                }

                // Ensure Doctor role exists
                if (!await _roleManager.RoleExistsAsync("Doctor"))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Doctor"));
                }

                // Assign role to the new user
                await _userManager.AddToRoleAsync(user, "Doctor");

                // Link and save doctor profile
                Doctor.UserId = user.Id;
                _context.Doctors.Add(Doctor);
                await _context.SaveChangesAsync();

                return RedirectToPage("/Admin/Doctors");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);

                await LoadDataAsync();
                return Page();
            }
        }
    }
}