using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using learnappapi.Data;
using learnappapi.Models;
using learnappapi.DTOs;


namespace learnappapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public StudentProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET api/studentprofile/profile
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var user = await _context.Users.FindAsync(GetUserId());
            if (user == null) return NotFound();
            return Ok(new
            {
                user.Id, user.FullName, user.Email, user.Role,
                user.Cgpa, user.Backlogs, user.College, user.Department, user.Year
            });
        }

        // PUT api/studentprofile/profile
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var user = await _context.Users.FindAsync(GetUserId());
            if (user == null) return NotFound();

            user.FullName   = dto.FullName;
            user.College    = dto.College;
            user.Department = dto.Department;
            user.Year       = dto.Year;
            user.Cgpa       = dto.Cgpa;
            user.Backlogs   = dto.Backlogs;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Profile updated successfully." });
        }

        // GET api/studentprofile/internships  — only eligible + active + not expired
        [HttpGet("internships")]
        public async Task<IActionResult> GetEligibleInternships()
        {
            var user = await _context.Users.FindAsync(GetUserId());
            if (user == null) return NotFound();

            var now = DateTime.UtcNow;

            // Fetch from DB first (without computed TimeSpan), then project in-memory
            var internships = (await _context.Internships
                .Where(i =>
                    i.IsActive &&
                    i.Deadline > now &&
                    i.FilledSlots < i.MaxSlots &&
                    (user.Cgpa == null || i.MinCgpa <= user.Cgpa) &&
                    (user.Backlogs == null || i.MaxBacklogs >= user.Backlogs))
                .ToListAsync())
                .Select(i => new
                {
                    i.InternshipId, i.Title, i.Description, i.Domain,
                    i.Duration, i.Location, i.MinCgpa, i.MaxBacklogs,
                    i.MaxSlots, i.FilledSlots, i.Deadline,
                    SlotsLeft    = i.MaxSlots - i.FilledSlots,
                    DeadlineDays = (int)(i.Deadline - now).TotalDays
                })
                .ToList();

            return Ok(internships);
        }


        // POST api/studentprofile/apply/{internshipId}
        [HttpPost("apply/{internshipId}")]
        public async Task<IActionResult> Apply(int internshipId)
        {
            var userId = GetUserId();
            var user   = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            var internship = await _context.Internships.FindAsync(internshipId);
            if (internship == null || !internship.IsActive || internship.Deadline <= DateTime.UtcNow)
                return BadRequest(new { message = "This internship is no longer available." });

            if (internship.FilledSlots >= internship.MaxSlots)
                return BadRequest(new { message = "This internship is full." });

            // Server-side eligibility re-check
            if (user.Cgpa < internship.MinCgpa)
                return BadRequest(new { message = $"Your CGPA ({user.Cgpa}) does not meet the minimum requirement of {internship.MinCgpa}." });

            if (user.Backlogs > internship.MaxBacklogs)
                return BadRequest(new { message = $"Your backlogs ({user.Backlogs}) exceed the allowed maximum of {internship.MaxBacklogs}." });

            // Check duplicate application
            var existing = await _context.Applications
                .AnyAsync(a => a.UserId == userId && a.InternshipId == internshipId);
            if (existing)
                return BadRequest(new { message = "You have already applied for this internship." });

            _context.Applications.Add(new Application
            {
                UserId       = userId,
                InternshipId = internshipId,
                Status       = "Pending",
                AppliedAt    = DateTime.UtcNow
            });
            internship.FilledSlots++;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Application submitted successfully!" });
        }

        // GET api/studentprofile/applications
        [HttpGet("applications")]
        public async Task<IActionResult> GetMyApplications()
        {
            var userId = GetUserId();
            var apps = await _context.Applications
                .Where(a => a.UserId == userId)
                .Include(a => a.Internship)
                .OrderByDescending(a => a.AppliedAt)
                .Select(a => new
                {
                    a.ApplicationId,
                    a.Status,
                    a.AppliedAt,
                    a.CertificateUrl,
                    a.CompletedAt,
                    Internship = new
                    {
                        a.Internship!.InternshipId,
                        a.Internship.Title,
                        a.Internship.Domain,
                        a.Internship.Duration,
                        a.Internship.Deadline
                    }
                })
                .ToListAsync();
            return Ok(apps);
        }

        // GET api/studentprofile/materials/{internshipId}
        [HttpGet("materials/{internshipId}")]
        public async Task<IActionResult> GetMaterials(int internshipId)
        {
            var userId = GetUserId();
            // Only accepted applicants can view materials
            var isAccepted = await _context.Applications
                .AnyAsync(a => a.UserId == userId && a.InternshipId == internshipId && a.Status == "Accepted");
            if (!isAccepted)
                return Forbid();

            var materials = await _context.Materials
                .Where(m => m.InternshipId == internshipId)
                .OrderByDescending(m => m.UploadedAt)
                .ToListAsync();
            return Ok(materials);
        }

        // GET api/studentprofile/feedback-status/{internshipId}
        [HttpGet("feedback-status/{internshipId}")]
        public async Task<IActionResult> GetFeedbackStatus(int internshipId)
        {
            var form = await _context.FeedbackForms
                .FirstOrDefaultAsync(f => f.InternshipId == internshipId);
            return Ok(new { isOpen = form?.IsOpen ?? false });
        }

        // POST api/studentprofile/feedback
        [HttpPost("feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] CreateFeedbackDto dto)
        {
            var userId = GetUserId();
            var form = await _context.FeedbackForms
                .FirstOrDefaultAsync(f => f.InternshipId == dto.InternshipId);

            if (form == null || !form.IsOpen)
                return BadRequest(new { message = "Feedback form is currently closed." });

            var alreadySubmitted = await _context.Feedbacks
                .AnyAsync(f => f.UserId == userId && f.InternshipId == dto.InternshipId);
            if (alreadySubmitted)
                return BadRequest(new { message = "You have already submitted feedback for this internship." });

            _context.Feedbacks.Add(new Feedback
            {
                UserId       = userId,
                InternshipId = dto.InternshipId,
                Rating       = dto.Rating,
                Comment      = dto.Comment,
                SubmittedAt  = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return Ok(new { message = "Feedback submitted successfully!" });
        }
    }
}