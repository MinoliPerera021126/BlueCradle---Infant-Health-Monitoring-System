using IHMS.Data;
using IHMS.Models;
using IHMS.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [Authorize(Roles = "Parent")]
    [ApiController]
    [Route("api/[controller]")]
    public class ParentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ParentController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/parent/register
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterParent([FromBody] Parent parent)
        {
            // Basic null check
            if (parent == null)
                return BadRequest("Invalid parent data.");

            // Check for duplicate email
            var existing = await _context.Parents
                .FirstOrDefaultAsync(p => p.Email == parent.Email);
            if (existing != null)
                return BadRequest("Email already exists.");

            // Hash the password before saving
            parent.PasswordHash = HashHelper.ComputeSha256Hash(parent.PasswordHash);

            _context.Parents.Add(parent);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Parent registered successfully", parentId = parent.ParentId });
        }

        // GET: api/parent
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Parent>>> GetAllParents()
        {
            return await _context.Parents.ToListAsync();
        }

        // GET: api/parent/by-email/{email}
        [HttpGet("by-email/{email}")]
        public async Task<IActionResult> GetParentByEmail(string email)
        {
            var parent = await _context.Parents.FirstOrDefaultAsync(p => p.Email == email);
            if (parent == null)
                return NotFound("Parent not found.");
            return Ok(new { parentId = parent.ParentId, fullName = parent.FirstName + " " + parent.LastName });
        }

    }
}
