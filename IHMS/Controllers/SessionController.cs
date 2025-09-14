using IHMS.Data;
using IHMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [Authorize(Roles = "Midwife")]
    [ApiController]
    [Route("api/[controller]")]
    public class SessionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SessionController(AppDbContext context)
        {
            _context = context;
        }

        // 🔒 Create new session (Midwife)
        [AllowAnonymous] // Allow anonymous access for session creation
        [HttpPost("create")]
        public async Task<IActionResult> CreateSession([FromBody] Session session)
        {
            if (session == null) return BadRequest("Invalid session data.");

            session.IsActive = true;
            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Session created successfully." });
        }

        // 🔒 Get all sessions (Midwife)
        [HttpGet("all")]
        public async Task<IActionResult> GetAllSessions()
        {
            var sessions = await _context.Sessions
                .OrderByDescending(s => s.ClinicDate)
                .ToListAsync();

            return Ok(sessions);
        }

        // 🔒 End session
        [HttpPost("end/{sessionId}")]
        [Authorize(Roles = "Midwife")]
        public async Task<IActionResult> EndSession(int sessionId)
        {
            var session = await _context.Sessions.FindAsync(sessionId);
            if (session == null) return NotFound("Session not found.");

            session.IsActive = false;
            await _context.SaveChangesAsync();

            return Ok("Session ended.");
        }
    }
}
