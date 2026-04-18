using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        public Patient()
        {
            Appointments = new List<Appointment>();
        }

        public int Id { get; set; }

        [MaxLength(100)]
        public string? FullName { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [NotMapped]
        public int Age
        {
            get
            {
                if (DateOfBirth == null) return 0;

                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Value.Year;

                if (DateOfBirth.Value.Date > today.AddYears(-age))
                    age--;

                return age;
            }
        }

        [MaxLength(20)]
        public string? Gender { get; set; }

        [MaxLength(150)]
        public string? Condition { get; set; }

        [MaxLength(50)]
        public string? Room { get; set; }

        public DateTime? LastVisit { get; set; }

        public string PatientStatus { get; set; } = "Active";

        // ---- Doctor relationship ----
        public int? AssignedDoctorId { get; set; }

        [ForeignKey("AssignedDoctorId")]
        public Doctor? Doctor { get; set; }

        // ---- Department relationship ----
        public int? DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }

        // Appointment relationship
        public List<Appointment> Appointments { get; set; }

        // Medical info - editable by Doctor/Nurse
        public string? Symptoms { get; set; }
        public string? Diagnosis { get; set; }
        public string? TreatmentPlan { get; set; }
        public string? Medication { get; set; }
        public string? DoctorNotes { get; set; }

        // Optional vitals
        public string? BloodPressure { get; set; }
        public int? HeartRate { get; set; }
        public double? Temperature { get; set; }
        public int? OxygenLevel { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}