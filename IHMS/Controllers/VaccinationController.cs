using IHMS.Data;
using IHMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VaccinationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VaccinationController(AppDbContext context)
        {
            _context = context;
        }

        // 🔒 Midwife updates vaccination record
        [HttpPost("update")]
        [Authorize(Roles = "Midwife")]
        public async Task<IActionResult> UpdateVaccination([FromBody] ChildVaccineSchedule vaccineRecord)
        {
            if (vaccineRecord == null)
                return BadRequest("Invalid vaccine record data.");

            _context.ChildVaccineSchedules.Add(vaccineRecord);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Vaccination record saved." });
        }

        // 🔒 Midwife gets vaccine names for dropdown
        [HttpGet("vaccines")]
        [Authorize(Roles = "Midwife")]
        public async Task<IActionResult> GetVaccines()
        {
            var vaccines = await _context.VaccineDetails
                .Select(v => new
                {
                    v.VaccineId,
                    v.VaccineName,
                    RecommendedAge = v.RecommendedAgeValue + " " + v.RecommendedAgeUnit
                })
                .ToListAsync();

            return Ok(vaccines);
        }
    }
}
