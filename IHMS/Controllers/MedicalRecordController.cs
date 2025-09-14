using IHMS.Data;
using IHMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicalRecordController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MedicalRecordController(AppDbContext context)
        {
            _context = context;
        }

        // 🔒 Midwife updates medical record
        [HttpPost("update")]
        [Authorize(Roles = "Midwife")]
        public async Task<IActionResult> UpdateMedicalRecord([FromBody] ChildMedicalHealth record)
        {
            if (record == null)
                return BadRequest("Invalid medical record data.");

            _context.ChildMedicalHealths.Add(record);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Medical record updated successfully." });
        }

        // 🔒 Midwife or Parent retrieves medical history by childId
        [HttpGet("history/{childId}")]
        [Authorize(Roles = "Midwife,Parent")]
        public async Task<IActionResult> GetMedicalHistory(int childId)
        {
            var records = await _context.ChildMedicalHealths
                .Where(m => m.ChildId == childId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();

            return Ok(records);
        }
    }
}
