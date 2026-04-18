using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public LoginModel(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [BindProperty(SupportsGet = true)]
        public string? Role { get; set; }

        [BindProperty]
        public string? SelectedRole { get; set; }

        // ReturnUrl is set by ASP.NET automatically when redirected to login
        // We capture it but IGNORE it — we always redirect by role instead
        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public bool RememberMe { get; set; } = false;
        }

        public void OnGet(string? role = null, string? returnUrl = null)
        {
            Role = role;
            ReturnUrl = returnUrl; // captured but not used for redirect
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Manual validation — avoids ModelState issues with empty fields on load
            if (string.IsNullOrWhiteSpace(Input.Email) || string.IsNullOrWhiteSpace(Input.Password))
            {
                ModelState.AddModelError(string.Empty, "Email and password are required.");
                return Page();
            }

            // 1. Find user
            var user = await _userManager.FindByEmailAsync(Input.Email.Trim());
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            // 2. Sign in — this sets the auth cookie
            var result = await _signInManager.PasswordSignInAsync(
                user,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }

            // 3. Get the user's real roles from the database
            var roles = await _userManager.GetRolesAsync(user);
            var effectiveRole = SelectedRole ?? Role ?? roles.FirstOrDefault();

            // 4. Always redirect by role — completely ignore ReturnUrl
            //    ReturnUrl was causing a redirect loop because the user
            //    hit /Admin/Dashboard before the cookie was set
            var destination = effectiveRole switch
            {
                "Doctor" => "/DoctorPages/DoctorDashboard",
                "Administrator" => "/Admin/Dashboard",
                "Receptionist" => "/Admin/Dashboard",
                "Nurse" => "/Admin/Dashboard",
                _ => "/Admin/Dashboard"
            };

            return LocalRedirect(destination);
        }
    }
}