using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        // ---- Link to Identity user (ADD THIS — needed for dashboard auth) ----
        public string? UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        // Maps to 'FullName' column
        public string FullName { get; set; } = string.Empty;

       
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public string Specialty { get; set; } = string.Empty;

        // Maps to 'ExperienceYears' column
        [Column("ExperienceYears")]
        public int Experience { get; set; }

        public int PatientsAttended { get; set; } = 0;

        // Total consultations revenue (optional)
        public decimal? Consultations { get; set; }

        public decimal Rating { get; set; } = 0;

        public string? AvailableDays { get; set; }

        public string? AvailableTime { get; set; }

        public string Status { get; set; } = "Available";

        // ---- Foreign key to Department ----
        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        // Contact info
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }

        // Room and fees
        public string? RoomNumber { get; set; }
        public decimal? ConsultationFee { get; set; }
    }
}
