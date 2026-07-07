using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using learnappapi.Data;
using learnappapi.Models;

namespace learnappapi.Controllers
{
    // 🎯 Maps directly to: api/internship
    [Route("api/[controller]")]
    [ApiController]
    public class InternshipController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InternshipController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔗 GET: api/internship (Fetches all saved listings for both Admin & Student dashboards)
        [HttpGet]
        public async Task<IActionResult> GetAllInternships()
        {
            try
            {
                var listings = await _context.Internships
                    .OrderByDescending(i => i.InternshipId)
                    .ToListAsync();
                    
                return Ok(listings);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching internships from database", error = ex.Message });
            }
        }

        // 📝 POST: api/internship (Handles adding a new position from your Admin Create form)
        [HttpPost]
        public async Task<IActionResult> CreateInternship([FromBody] Internship newInternship)
        {
            if (newInternship == null)
            {
                return BadRequest(new { message = "Invalid internship data payload provided." });
            }

            try
            {
                _context.Internships.Add(newInternship);
                await _context.SaveChangesAsync();
                
                return Ok(new { message = "Internship created successfully! 🚀" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Database error saving the internship profile.", error = ex.Message });
            }
        }
    }
}