using IHMS.Data;
using IHMS.Dtos;
using IHMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChildMedicalHealthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChildMedicalHealthController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/childmedicalhealth/add
        [HttpPost("add")]
        public async Task<IActionResult> AddMedicalRecord([FromBody] ChildMedicalHealthDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid record data.");

            var record = new ChildMedicalHealth
            {
                HealthRecordId=dto.HealthRecordId,
                ChildId = dto.ChildId,
                Date = dto.Date,
                Weight = dto.Weight,
                Height = dto.Height,
                HeadCircumference= dto.HeadCircumference,
                Notes = dto.Notes,
                UpdatedBy= dto.UpdatedBy
            };
            _context.ChildMedicalHealths.Add(record);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Medical record added successfully." });
        }

        // GET: api/childmedicalhealth/by-child/1
        [HttpGet("by-child/{childId}")]
        public async Task<IActionResult> GetMedicalHistory(int childId)
        {
            var history = await _context.ChildMedicalHealths
                .Where(h => h.ChildId == childId)
                .OrderByDescending(h => h.Date)
                .ToListAsync();

            return Ok(history);
        }
    }
}
