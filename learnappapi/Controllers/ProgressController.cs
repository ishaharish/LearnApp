using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using learnappapi.Data;
using learnappapi.Models;

namespace learnappapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProgressController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProgressController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🎯 1. TOGGLE PROGRESS STATUS (POST: api/progress/toggle)
        [HttpPost("toggle")]
        public async Task<IActionResult> ToggleProgress([FromBody] ProgressToggleDto dto)
        {
            if (dto == null) return BadRequest();

            // Check if user has already marked this checkbox node complete
            var existingProgress = await _context.StudentProgresses
                .FirstOrDefaultAsync(p => p.StudentId == dto.StudentId && p.MaterialId == dto.MaterialId);

            if (existingProgress != null)
            {
                // Unchecked state: Delete the junction row trace entry
                _context.StudentProgresses.Remove(existingProgress);
                await _context.SaveChangesAsync();
                return Ok(new { completed = false, message = "Module marked incomplete." });
            }
            else
            {
                // Checked state: Append new completion row matrix matching definitions
                var newProgress = new StudentProgress
                {
                    StudentId = dto.StudentId,
                    MaterialId = dto.MaterialId,
                    CompletedAt = DateTime.Now
                };

                _context.StudentProgresses.Add(newProgress);
                await _context.SaveChangesAsync();
                return Ok(new { completed = true, message = "Module marked complete!" });
            }
        }

        // . LIVE CALCULATE TRACK PERCENTAGE (GET: api/progress/percentage/{studentId}/{internshipId})
        [HttpGet("percentage/{studentId}/{internshipId}")]
        public async Task<IActionResult> GetTrackPercentage(int studentId, int internshipId)
        {
            // 1. Get the total syllabus count uploaded for this explicit internship track id
            var totalMaterialsCount = await _context.Materials
                .Where(m => m.InternshipId == internshipId)
                .CountAsync();

            if (totalMaterialsCount == 0)
            {
                return Ok(new { progressPercentage = 0 });
            }

            // 2. Get total completed rows joined against parent track specifications safely
            var completedMaterialsCount = await _context.StudentProgresses
                .Where(p => p.StudentId == studentId && _context.Materials.Any(m => m.MaterialId == p.MaterialId && m.InternshipId == internshipId))
                .CountAsync();

            // 3. Round up mathematical operations to an exact integer format output block
            int roundedPercentage = (int)Math.Round(((double)completedMaterialsCount / totalMaterialsCount) * 100);
            return Ok(new { progressPercentage = roundedPercentage });
        }
    }

    public class ProgressToggleDto
    {
        public int StudentId { get; set; }
        public int MaterialId { get; set; }
    }
}