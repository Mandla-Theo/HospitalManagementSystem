using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Areas.Identity.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required]
            public string FullName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Passwords do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;

            [Required]
            public string Role { get; set; } = string.Empty;

            // Doctor specific
            public string? Specialty { get; set; }
            public string? Department { get; set; }
            public string? PracticeAddress { get; set; }

            // General
            public string? Address { get; set; }
            public string? Gender { get; set; }
            public DateTime? DateOfBirth { get; set; }

            [Phone]
            public string? PhoneNumber { get; set; }
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            string[] validRoles = { "Administrator", "Receptionist", "Doctor", "Nurse" };

            if (!validRoles.Contains(Input.Role))
            {
                ModelState.AddModelError(string.Empty, "Invalid role selected.");
                return Page();
            }

            // 1. Create the Identity user
            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                FullName = Input.FullName,
                PhoneNumber = Input.PhoneNumber,
                Specialty = Input.Specialty,
                Address = Input.Address,
                PracticeAddress = Input.PracticeAddress,
                Gender = Input.Gender,
                DateOfBirth = Input.DateOfBirth,
                RoleType = Input.Role,
                CreatedAt = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, Input.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return Page();
            }

            // 2. Ensure roles exist
            foreach (var role in validRoles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));
            }

            // 3. Assign role to the user
            await _userManager.AddToRoleAsync(user, Input.Role);

            // 4. If registering as Doctor, create the Doctor record automatically
            //    This links the login account to a Doctors table row via UserId
            if (Input.Role == "Doctor")
            {
                // Find the DepartmentId if a department name was provided
                // If no department selected yet, default to the first department or leave 0
                int departmentId = 1; // default fallback

                if (!string.IsNullOrWhiteSpace(Input.Department))
                {
                    var dept = await _context.Departments
                        .FirstOrDefaultAsync(d => d.Name == Input.Department);

                    if (dept != null)
                        departmentId = dept.Id;
                }

                // If a Doctor profile already exists for this email, link it to this user
                var existingDoctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Email == user.Email);
                if (existingDoctor != null)
                {
                    existingDoctor.UserId = user.Id;
                    existingDoctor.FullName = Input.FullName;
                    existingDoctor.Specialty = Input.Specialty ?? existingDoctor.Specialty;
                    existingDoctor.PhoneNumber = Input.PhoneNumber ?? existingDoctor.PhoneNumber;
                    existingDoctor.DepartmentId = departmentId;
                    existingDoctor.Status = existingDoctor.Status ?? "Available";
                    await _context.SaveChangesAsync();
                }
                else
                {
                    var doctor = new Doctor
                    {
                        // Link to the Identity user — this is what the dashboard uses to find the doctor
                        UserId = user.Id,

                        FullName = Input.FullName,
                        Specialty = Input.Specialty ?? "General",
                        Email = Input.Email,
                        PhoneNumber = Input.PhoneNumber,
                        DepartmentId = departmentId,
                        Status = "Available",
                        Rating = 0,
                        Experience = 0,
                    };

                    _context.Doctors.Add(doctor);
                    await _context.SaveChangesAsync();
                }
            }

            // 5. Sign in and redirect
            await _signInManager.SignInAsync(user, isPersistent: false);

            return Input.Role switch
            {
                "Administrator" => RedirectToPage("/Admin/Dashboard"),
                "Doctor" => RedirectToPage("/DoctorPages/DoctorDashboard"),
                "Receptionist" => RedirectToPage("/Admin/Dashboard"),
                "Nurse" => RedirectToPage("/Admin/Dashboard"),
                _ => RedirectToPage("/Index")
            };
        }
    }
}