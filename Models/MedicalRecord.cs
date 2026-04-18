using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }

        // ---------------- PATIENT ----------------
        [Required]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        // ---------------- DOCTOR ----------------
        [Required]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        // ---------------- OPTIONAL APPOINTMENT ----------------
        // Link to an appointment when the record was created during/after an appointment
        public int? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        // ---------------- MEDICAL INFO ----------------
        [MaxLength(500)]
        public string? Symptoms { get; set; }

        [MaxLength(500)]
        public string? Diagnosis { get; set; }

        [MaxLength(500)]
        public string? TreatmentPlan { get; set; }

        [MaxLength(500)]
        public string? Medication { get; set; }

        [MaxLength(1000)]
        public string? DoctorNotes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}