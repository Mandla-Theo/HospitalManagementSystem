using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? HOD { get; set; }
        public string? Admin { get; set; }

        public int ICUBedsTotal { get; set; }
        public int ICUBedsAvailable { get; set; }

        // Navigation properties — ICollection is preferred over List for EF Core
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
        public ICollection<Patient> Patients { get; set; } = new List<Patient>();

        // Keep these only if used elsewhere — the Departments Index page no longer needs them
        [NotMapped]
        public int DoctorCount { get; set; }

        [NotMapped]
        public int PatientCount { get; set; }
    }
}