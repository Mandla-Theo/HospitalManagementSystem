using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HospitalManagementSystem.Pages.Admin
{
    [Authorize(Roles = "Administrator,Receptionist,Nurse,Doctor")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DashboardModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------- SUMMARY COUNTS ----------------
        public int TotalDoctors { get; set; }
        public int TotalNurses { get; set; }
        public int TotalPatients { get; set; }
        public int TotalDepartments { get; set; }

        public int DoctorsAvailableToday { get; set; }
        public int AppointmentsToday { get; set; }
        public int EmergencyCasesToday { get; set; }

        // ---------------- DEPARTMENT OVERVIEW ----------------
        public class DepartmentStats
        {
            public string Name { get; set; } = "";
            public int PatientCount { get; set; }
            public int DoctorCount { get; set; }
            public int TreatedPercentage { get; set; }
        }

        public List<DepartmentStats> DepartmentOverview { get; set; } = new();

        // ---------------- RECENT APPOINTMENTS ----------------
        public List<Appointment> RecentAppointments { get; set; } = new();

        // ---------------- EMERGENCY CONDITIONS ----------------
        private static readonly List<string> EmergencyConditions = new()
        {
            "Cardiac Arrest",
            "Heart Attack (Myocardial Infarction)",
            "Severe Chest Pain (Angina)",
            "Stroke (CVA)",
            "Seizures (Uncontrolled)",
            "Respiratory Failure",
            "Severe Asthma Attack",
            "Choking / Airway Obstruction",
            "Severe Bleeding",
            "Internal Bleeding",
            "Shock",
            "Severe Burns (2nd/3rd Degree)",
            "Head Injury (Severe Trauma)",
            "Multiple Fractures",
            "Spinal Injury",
            "Sepsis",
            "Eclampsia / Obstetric Emergency"
        };

        public async Task OnGetAsync()
        {
            var today = DateTime.Today;

            // ---------------- USERS ----------------
            TotalDoctors = await _context.ApplicationUsers
                .Where(u => u.RoleType == "Doctor")
                .CountAsync();

            TotalNurses = await _context.ApplicationUsers
                .Where(u => u.RoleType == "Nurse")
                .CountAsync();

            // ---------------- CORE TABLES ----------------
            TotalPatients = await _context.Patients.CountAsync();
            TotalDepartments = await _context.Departments.CountAsync();

            // ---------------- DOCTORS ----------------
            DoctorsAvailableToday = await _context.Doctors
                .CountAsync(d => d.Status == "Available");

            // ---------------- APPOINTMENTS TODAY ----------------
            AppointmentsToday = await _context.Appointments
                .CountAsync(a =>
                    a.AppointmentDate >= today &&
                    a.AppointmentDate < today.AddDays(1) &&
                    (a.Status == AppointmentStatus.Pending ||
                     a.Status == AppointmentStatus.Confirmed)
                );

            // ---------------- EMERGENCY CASES ----------------
            EmergencyCasesToday = await _context.Patients
                .CountAsync(p =>
                    p.CreatedAt >= today &&
                    p.CreatedAt < today.AddDays(1) &&
                    p.Condition != null &&
                    EmergencyConditions.Contains(p.Condition)
                );

            // ---------------- DEPARTMENT OVERVIEW ----------------
            DepartmentOverview = await _context.Departments
                .Select(d => new DepartmentStats
                {
                    Name = d.Name,

                    PatientCount = _context.Patients
                        .Count(p => p.DepartmentId == d.Id),

                    DoctorCount = _context.Doctors
                        .Count(doc => doc.DepartmentId == d.Id),

                    TreatedPercentage =
                        _context.Patients
                            .Where(p => p.DepartmentId == d.Id)
                            .Count(p => p.PatientStatus == "Discharged") * 100
                        /
                        (_context.Patients.Count(p => p.DepartmentId == d.Id) == 0
                            ? 1
                            : _context.Patients.Count(p => p.DepartmentId == d.Id))
                })
                .ToListAsync();

            // ---------------- RECENT APPOINTMENTS (REAL DATA) ----------------
            RecentAppointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Department)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.AppointmentTime)
                .Take(5)
                .ToListAsync();
        }
    }
}