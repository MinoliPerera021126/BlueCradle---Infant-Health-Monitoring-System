using IHMS.Data;
using IHMS.Dtos;
using IHMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IHMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChildController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChildController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/child/register
        [HttpPost("register")]
        public async Task<IActionResult> RegisterChild([FromBody] ChildCreateDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid child data.");

            // Optional: check if parent exists
            var parent = await _context.Parents.FindAsync(dto.ParentId);
            if (parent == null)
                return BadRequest("Parent not found.");

            var child = new Child
            {
                FullName = dto.FullName,
                DOB = dto.DOB,
                Gender = dto.Gender,
                BirthCertNo = dto.BirthCertNo,
                PHMArea = dto.PHMArea,
                ParentId = dto.ParentId
            };

            _context.Children.Add(child);
            await _context.SaveChangesAsync();

            var vaccines = await _context.VaccineDetails.ToListAsync();
            var schedule = new List<ChildVaccineSchedule>();

            foreach (var v in vaccines)
            {
                // Calculate due date
                DateOnly dueDate = v.RecommendedAgeUnit.ToLower() switch
                {
                    "days" => child.DOB.AddDays(v.RecommendedAgeValue),
                    "weeks" => child.DOB.AddDays(v.RecommendedAgeValue * 7),
                    "months" => child.DOB.AddMonths(v.RecommendedAgeValue),
                    "years" => child.DOB.AddYears(v.RecommendedAgeValue),
                    _ => child.DOB
                };

                schedule.Add(new ChildVaccineSchedule
                {
                    ChildId = child.ChildId,
                    VaccineId = v.VaccineId,
                    DueDate = dueDate,
                    Status = "Pending",
                    Notes = null
                });
            }

            _context.ChildVaccineSchedules.AddRange(schedule);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Child registered successfully", childId = child.ChildId });
        }

        // GET: api/child/by-parent/{parentId}
        [HttpGet("by-parent/{parentId}")]
        public async Task<IActionResult> GetChildrenByParentId(int parentId)
        {
            // Extract parent ID from JWT claims
            var parentIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(parentIdClaim, out int parentID))
            {
                return BadRequest("Invalid parent ID.");
            }

            var children = await _context.Children
                .Where(c => c.ParentId == parentId)
                .Select(c => new
                {
                    childId = c.ChildId,
                    fullName = c.FullName
                })
                .ToListAsync();

            return Ok(children);
        }

        // GET: api/child/{childId}
        [HttpGet("{childId}")]
        public async Task<IActionResult> GetChildById(int childId)
        {
            var child = await _context.Children.FindAsync(childId);
            if (child == null)
                return NotFound("Child not found.");
            return Ok(child);
        }
    }
}
