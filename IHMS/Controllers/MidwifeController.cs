using IHMS.Data;
using IHMS.Models;
using IHMS.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [Authorize(Roles = "Midwife")]
    [ApiController]
    [Route("api/[controller]")]
    public class MidwifeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MidwifeController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/midwife/register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterMidwife([FromBody] Midwife midwife)
        {
            if (midwife == null)
                return BadRequest("Invalid midwife data.");

            // Optional: check if midwife already exists
            var exists = await _context.Midwives
                .FirstOrDefaultAsync(m => m.Email == midwife.Email || m.EmployeeId == midwife.EmployeeId);

            if (exists != null)
                return BadRequest("Midwife with this email or employee ID already exists.");

            // Hash the password before saving
            midwife.PasswordHash = HashHelper.ComputeSha256Hash(midwife.PasswordHash);

            // NOTE: We'll add validation from moh_sample_db in a future step
            _context.Midwives.Add(midwife);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Midwife registered successfully", midwifeId = midwife.MidwifeId });
        }

        // GET: api/midwife
        [HttpGet]
        public async Task<IActionResult> GetAllMidwives()
        {
            var midwives = await _context.Midwives.ToListAsync();
            return Ok(midwives);
        }
    }
}
