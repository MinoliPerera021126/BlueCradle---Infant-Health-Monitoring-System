using IHMS.Data;
using IHMS.Dtos;
using IHMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AppointmentController(AppDbContext context)
        {
            _context = context;
        }

        // 🔒 Parents book appointments
        [HttpPost("book")]
        [Authorize(Roles = "Parent")]
        public async Task<IActionResult> BookAppointment([FromBody] Appointment appointment)
        {
            if (appointment == null)
                return BadRequest("Invalid appointment data.");

            // Validate child exists
            var child = await _context.Children.FindAsync(appointment.ChildId);
            if (child == null)
                return BadRequest("Child not found.");

            // Validate session exists and is active
            var session = await _context.Sessions.FindAsync(appointment.SessionId);
            if (session == null || !session.IsActive)
                return BadRequest("Selected clinic session is not active.");

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Return the child's name in the response (not stored)
            return Ok(new
            {
                message = "Appointment booked successfully.",
                appointmentId = appointment.AppointmentId,
                childName = child.FullName
            });
        }

        // 🔒 Midwives view appointments for a session
        [HttpGet("/api/appointment/by-session/{sessionId}")]
        [Authorize(Roles = "Midwife")]
        public async Task<IActionResult> GetAppointmentsBySession(int sessionId)
        {
            var appointments = await _context.Appointments
                .Include(a => a.Session)
                .Include(a => a.Child)
                .Where(a => a.SessionId == sessionId)
                .ToListAsync();

            return Ok(appointments);
        }

        // 🔒 Midwife ends session (optional enhancement)
        [HttpPost("end-session/{sessionId}")]
        [Authorize(Roles = "Midwife")]
        public async Task<IActionResult> EndSession(int sessionId)
        {
            var session = await _context.Sessions.FindAsync(sessionId);
            if (session == null) return NotFound("Session not found.");

            session.IsActive = false;
            await _context.SaveChangesAsync();
            return Ok("Session ended.");
        }
    
        // vacc + med
        [HttpPost("complete-checkup")]
        [Authorize(Roles = "Midwife")]
        public async Task<IActionResult> CompleteCheckup([FromBody] AppointmentUpdateDto data)
        {
            if (data == null)
                return BadRequest("Invalid request.");

            // Find existing vaccine schedule record by recordId
            var vaccineRecord = await _context.ChildVaccineSchedules
                .FirstOrDefaultAsync(v => v.RecordId == data.ScheduleId);

            if (vaccineRecord == null)
            {
                return NotFound("Vaccine schedule record not found.");
            }

            // Update vaccine record fields
            vaccineRecord.DateAdministered = data.GivenDate;
            vaccineRecord.Status = data.VaccineStatus;
            vaccineRecord.Notes = data.VaccineNotes;

            // Add new medical record
            var medicalRecord = new ChildMedicalHealth
            {
                ChildId = data.ChildId,
                Date = data.MedicalDate,
                Weight = data.Weight,
                Height = data.Height,
                HeadCircumference = data.HeadCircumference,
                Notes = data.MedicalNotes,
                UpdatedBy = data.UpdatedBy
            };
            _context.ChildMedicalHealths.Add(medicalRecord);

            await _context.SaveChangesAsync();

            return Ok("Child vaccination and medical data updated successfully.");
        }

        // active session
        [HttpGet("/api/session/active")]
        [Authorize(Roles = "Parent,Midwife")]
        public async Task<IActionResult> GetActiveSession()
        {
            var session = await _context.Sessions.FirstOrDefaultAsync(s => s.IsActive);
            if (session == null)
                return NotFound("No active session.");

            return Ok(new
            {
                sessionId = session.SessionId,
                clinicDate = session.ClinicDate.ToString("yyyy-MM-dd"),
                startTime = session.StartTime.ToString("HH:mm"),
                endTime = session.EndTime.ToString(@"HH:mm")
            });
        }

    }
}
