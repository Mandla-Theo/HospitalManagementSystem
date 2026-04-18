using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        // ---------------- BASIC USER INFO ----------------

        [MaxLength(100)]
        public string? FullName { get; set; }

        [MaxLength(20)]
        public string? RoleType { get; set; } = "Patient";
        // Administrator, Doctor, Nurse, Receptionist, Patient


        // ---------------- DOCTOR / STAFF FIELDS ----------------

        [MaxLength(100)]
        public string? Specialty { get; set; }

        public int ExperienceYears { get; set; } = 0;

        public int PatientsAttended { get; set; } = 0;

        public int Consultations { get; set; } = 0;

        public double Rating { get; set; } = 0;

        [MaxLength(50)]
        public string? AvailableDays { get; set; }   // e.g. Mon-Fri

        [MaxLength(50)]
        public string? AvailableTime { get; set; }   // e.g. 08:00-16:00

        [MaxLength(200)]
        public string? PracticeAddress { get; set; }

        [MaxLength(30)]
        public string? Shift { get; set; }           // Morning / Afternoon / Night

        [MaxLength(30)]
        public string Status { get; set; } = "Available";
        // Available, Busy, On Leave


        // ---------------- PATIENT FIELDS ----------------

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        [MaxLength(150)]
        public string? Condition { get; set; }

        [MaxLength(50)]
        public string? Room { get; set; }

        public DateTime? LastVisit { get; set; }

        [MaxLength(30)]
        public string PatientStatus { get; set; } = "Active";
        // Active, Admitted, Discharged


        // ---------------- SYSTEM FIELDS ----------------

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }


        // ---------------- RELATIONSHIPS ----------------

        public int? DepartmentId { get; set; }

        public Department? Department { get; set; }
    }
}