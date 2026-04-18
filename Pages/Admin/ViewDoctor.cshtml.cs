using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin
{
    public class ViewDoctorModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ViewDoctorModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Doctor? Doctor { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Doctor = await _context.Doctors
                .Include(d => d.Department)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (Doctor == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}