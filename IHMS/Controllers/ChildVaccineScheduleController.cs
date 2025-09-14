using IHMS.Data;
using IHMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChildVaccineScheduleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChildVaccineScheduleController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/childvaccineschedule/by-child/{childId}
        [HttpGet("by-child/{childId}")]
        public async Task<IActionResult> GetScheduleForChild(int childId)
        {
            var schedule = await _context.ChildVaccineSchedules
                .Where(s => s.ChildId == childId)
                .Include(s => s.VaccineDetails)
                .Select(s => new
                {
                    s.RecordId, 
                    s.ChildId,
                    s.VaccineId,
                    VaccineName = s.VaccineDetails.VaccineName,
                    s.DueDate,
                    s.Status,
                    s.Notes
                })
                .ToListAsync();

            return Ok(schedule); // Always return 200 OK, even if empty
        }


        // PUT: api/childvaccineschedule/update/{scheduleId}
        [HttpPut("update/{scheduleId}")]
        public async Task<IActionResult> UpdateVaccineStatus(int scheduleId, [FromBody] ChildVaccineSchedule updated)
        {
            var existing = await _context.ChildVaccineSchedules.FindAsync(scheduleId);
            if (existing == null)
                return NotFound("Schedule record not found.");

            existing.Status = updated.Status;
            existing.DateAdministered = updated.DateAdministered;
            existing.Notes = updated.Notes;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Vaccine record updated." });
        }
    }
}
