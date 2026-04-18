using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Pages.Admin.Departments
{
    [Authorize(Roles = "Administrator,Nurse,Doctor,Receptionist")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Switch from IList<Department> to IList<DepartmentViewModel>
        public IList<DepartmentViewModel> Departments { get; set; } = new List<DepartmentViewModel>();

        public async Task OnGetAsync()
        {
            Departments = await _context.Departments
     .AsNoTracking()
     .Select(d => new DepartmentViewModel
     {
         Id = d.Id,
         Name = d.Name ?? string.Empty,
         HOD = d.HOD ?? string.Empty,
         ICUBedsAvailable = d.ICUBedsAvailable,
         ICUBedsTotal = d.ICUBedsTotal,
         DoctorCount = d.Doctors.Count,
         PatientCount = d.Patients.Count
     })
     .ToListAsync();
        }
    }

    // ViewModel — add this in the same file or move to a ViewModels/ folder
    public class DepartmentViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string HOD { get; set; } = string.Empty;
        public int ICUBedsAvailable { get; set; }
        public int ICUBedsTotal { get; set; }
        public int DoctorCount { get; set; }
        public int PatientCount { get; set; }
    }
}