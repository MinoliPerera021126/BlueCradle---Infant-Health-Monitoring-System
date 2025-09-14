using IHMS.Data;
using IHMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IHMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VaccineDetailsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VaccineDetailsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/vaccinedetails
        [HttpGet]
        public async Task<IActionResult> GetAllVaccines()
        {
            var vaccines = await _context.VaccineDetails.ToListAsync();
            return Ok(vaccines);
        }

        // Optional: GET by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetVaccine(int id)
        {
            var vaccine = await _context.VaccineDetails.FindAsync(id);
            if (vaccine == null)
                return NotFound("Vaccine not found.");

            return Ok(vaccine);
        }
    }
}
