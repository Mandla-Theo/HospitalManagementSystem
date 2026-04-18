using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    /// <summary>
    /// Handles appointment status updates from the Doctor Dashboard.
    /// Route: PATCH /api/appointments/{id}/status
    /// </summary>
    [ApiController]
    [Route("api/appointments")]
    [Authorize(Roles = "Doctor")]
    public class AppointmentsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public AppointmentsApiController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ── PATCH /api/appointments/{id}/status ─────────────────────────
        // Body: { "status": "Confirmed", "notes": "Bring ECG results" }
        // Valid status values (matching your AppointmentStatus enum):
        //   Pending | Confirmed | InProgress | Cancelled
        [HttpPatch("{id}/status")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateStatusRequest request)
        {
            // 1. Parse string → AppointmentStatus enum
            if (!Enum.TryParse<AppointmentStatus>(request.Status, ignoreCase: true, out var parsedStatus))
                return BadRequest(new { error = "Invalid status. Use: Pending, Confirmed, InProgress, or Cancelled." });

            // 2. Doctor dashboard only allows Confirmed or Cancelled
            if (parsedStatus != AppointmentStatus.Confirmed && parsedStatus != AppointmentStatus.Cancelled)
                return BadRequest(new { error = "Doctors can only set status to Confirmed or Cancelled." });

            // 3. Load the appointment
            var appointment = await _db.Appointments
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                return NotFound(new { error = "Appointment not found." });

            // 4. Security: logged-in doctor must own this appointment
            var userId = _userManager.GetUserId(User);

            var doctor = await _db.Doctors
                .FirstOrDefaultAsync(d => d.UserId == userId);

            if (doctor == null || appointment.DoctorId != doctor.Id)
                return Forbid(); // 403 — can only update own appointments

            // 5. Apply the update
            appointment.Status = parsedStatus;
            appointment.DoctorNotes = request.Notes?.Trim();
            appointment.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Ok(new { success = true, id, status = parsedStatus.ToString() });
        }

        // ── Request body model ───────────────────────────────────────────
        public class UpdateStatusRequest
        {
            public string Status { get; set; } = string.Empty;
            public string? Notes { get; set; }
        }
    }
}
