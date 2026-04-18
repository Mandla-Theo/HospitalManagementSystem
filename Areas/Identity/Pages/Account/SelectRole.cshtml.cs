using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HospitalManagementSystem.Areas.Identity.Pages.Account
{
    public class SelectRoleModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? Role { get; set; }

        public void OnGet()
        {
            // Role can be used to pre-fill the login page if desired
        }
    }
}