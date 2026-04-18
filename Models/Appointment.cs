using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Appointment
    {
        public string? DoctorNotes { get; set; }   // Doctor's message when confirming/declining

        public DateTime? UpdatedAt { get; set; }   // Timestamp of last status change


        public int Id { get; set; }

        // ---------------- PATIENT ----------------
        [Required]
        public int PatientId { get; set; }

        public Patient? Patient { get; set; }

        // ---------------- DOCTOR — changed from string to int ----------------
        [Required]
        public int DoctorId { get; set; }

        [ForeignKey("DoctorId")]
        public Doctor? Doctor { get; set; }

        // ---------------- DEPARTMENT ----------------
        public int? DepartmentId { get; set; }

        public Department? Department { get; set; }

        // ---------------- DATE & TIME ----------------
        [Required]
        public DateTime AppointmentDate { get; set; }

        public TimeSpan? AppointmentTime { get; set; }

        public int BookedById { get; set; }        // receptionist's id

        // ---------------- DETAILS ----------------
        [MaxLength(200)]
        public string? Reason { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        [MaxLength(50)]
        public string Type { get; set; } = "Consultation";

        public int Duration { get; set; } = 30;

        // ---------------- EXTRA ----------------
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}