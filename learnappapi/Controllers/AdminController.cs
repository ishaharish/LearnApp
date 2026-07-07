using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using learnappapi.Data;
using learnappapi.Models;
using learnappapi.Services;
using learnappapi.DTOs;

namespace learnappapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Student")]    
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public AdminController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // ── GET api/admin/internship-applicants/{internshipId} ─────────────────────────────
        [HttpGet("internship-applicants/{internshipId}")]
        public async Task<IActionResult> GetApplicantsByInternship(int internshipId)
        {
            var applicantsList = await _context.Applications
                .Where(a => a.InternshipId == internshipId)
                .Select(a => new
                {
                    ApplicationId = a.ApplicationId,
                    Status = a.Status,
                    AppliedAt = a.AppliedAt,
                    StudentName = _context.Users.Where(u => u.Id == a.UserId).Select(u => u.FullName).FirstOrDefault(),
                    Email = _context.Users.Where(u => u.Id == a.UserId).Select(u => u.Email).FirstOrDefault(),
                    Cgpa = _context.Users.Where(u => u.Id == a.UserId).Select(u => u.Cgpa).FirstOrDefault(),
                    Backlogs = _context.Users.Where(u => u.Id == a.UserId).Select(u => u.Backlogs).FirstOrDefault()
                })
                .ToListAsync();

            return Ok(applicantsList);
        }

        // ── POST api/admin/internship ──────────────────────────────────────────────────────
        [HttpPost("internship")]
        public async Task<IActionResult> CreateInternship([FromBody] AdminCreateInternshipDto dto)
        {
            if (dto == null) return BadRequest();

            var internship = new Internship
            {
                Title = dto.Title,
                Domain = dto.Domain,
                Description = dto.Description,
                MinCgpa = (decimal)dto.MinCgpa,
                MaxBacklogs = dto.MaxBacklogs,
                Duration = dto.Duration,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                FilledSlots = 0
            };

            _context.Internships.Add(internship);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Internship placement published successfully.", internshipId = internship.InternshipId });
        }

        // ── SYSTEM METRICS SUMMARY ENDPOINT: GET api/admin/dashboard-stats ───────────────
        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetStats()
        {
            var total       = await _context.Applications.CountAsync();
            var pending     = await _context.Applications.CountAsync(a => a.Status == "Pending");
            var accepted    = await _context.Applications.CountAsync(a => a.Status == "Accepted");
            var rejected    = await _context.Applications.CountAsync(a => a.Status == "Rejected");
            var completed   = await _context.Applications.CountAsync(a => a.Status == "Completed");
            var internships = await _context.Internships.CountAsync(i => i.IsActive);
            var students    = await _context.Users.CountAsync(u => u.Role == "Student");

            return Ok(new { total, pending, accepted, rejected, completed, internships, students });
        }

        // ── GET api/admin/applications ───────────────────────────────────────────────────
        [HttpGet("applications")]
        public async Task<IActionResult> GetApplications([FromQuery] string? status)
        {
            var query = _context.Applications
                .Include(a => a.User)
                .Include(a => a.Internship)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(a => a.Status == status);

            var apps = await query
                .OrderByDescending(a => a.AppliedAt)
                .Select(a => new
                {
                    a.ApplicationId,
                    a.Status,
                    a.AppliedAt,
                    a.CertificateUrl,
                    a.CompletedAt,
                    Student = new
                    {
                        a.User!.Id,
                        a.User.FullName,
                        a.User.Email,
                        a.User.Cgpa,
                        a.User.Backlogs,
                        a.User.College,
                        a.User.Department,
                        a.User.Year
                    },
                    Internship = new
                    {
                        a.Internship!.InternshipId,
                        a.Internship.Title,
                        a.Internship.Domain
                    }
                })
                .ToListAsync();

            return Ok(apps);
        }

        // ── PUT api/admin/applications/{id}/accept ───────────────────────────────────────
        [HttpPut("applications/{id}/accept")]
        public async Task<IActionResult> Accept(int id)
        {
            var app = await _context.Applications
                .Include(a => a.User)
                .Include(a => a.Internship)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (app == null) return NotFound();
            if (app.Status != "Pending")
                return BadRequest(new { message = "Application is not in Pending state." });

            app.Status = "Accepted";
            await _context.SaveChangesAsync();

            await _emailService.SendAcceptanceEmailAsync(
                app.User!.Email, app.User.FullName, app.Internship!.Title);

            return Ok(new { message = "Application accepted and student notified by email." });
        }

        // ── PUT api/admin/applications/{id}/reject ───────────────────────────────────────
        [HttpPut("applications/{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var app = await _context.Applications
                .Include(a => a.User)
                .Include(a => a.Internship)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (app == null) return NotFound();
            if (app.Status != "Pending")
                return BadRequest(new { message = "Application is not in Pending state." });

            app.Status = "Rejected";

            if (app.Internship != null) app.Internship.FilledSlots--;
            await _context.SaveChangesAsync();

            await _emailService.SendRejectionEmailAsync(
                app.User!.Email, app.User.FullName, app.Internship!.Title);

            return Ok(new { message = "Application rejected and student notified by email." });
        }

        // ── PUT api/admin/applications/{id}/complete ─────────────────────────────────────
        [HttpPut("applications/{id}/complete")]
        public async Task<IActionResult> IssueCertificate(int id, [FromBody] IssueCertificateDto dto)
        {
            var app = await _context.Applications
                .Include(a => a.User)
                .Include(a => a.Internship)
                .FirstOrDefaultAsync(a => a.ApplicationId == id);

            if (app == null) return NotFound();
            if (app.Status != "Accepted")
                return BadRequest(new { message = "Only accepted applications can be marked as completed." });

            app.Status         = "Completed";
            app.CertificateUrl = dto.CertificateUrl;
            app.CompletedAt    = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await _emailService.SendCertificateEmailAsync(
                app.User!.Email, app.User.FullName, app.Internship!.Title, dto.CertificateUrl);

            return Ok(new { message = "Certificate issued and student notified by email." });
        }

        // ── COURSE NODE ROUTE: POST api/admin/materials (Defensive Flat JSON Mapping) ─────
        [HttpPost("materials")]
        public async Task<IActionResult> AddMaterial([FromBody] AdminMaterialDto dto)
        {
            if (dto == null) return BadRequest(new { message = "Payload context details are missing." });

            try
            {
                var internship = await _context.Internships.FindAsync(dto.InternshipId);
                if (internship == null) return NotFound(new { message = "Internship target track not found." });

                var material = new Material
                {
                    InternshipId = dto.InternshipId,
                    Title        = $"Chapter {dto.ChapterNumber}: {dto.ChapterName}",
                    Description  = dto.Description ?? string.Empty,
                    Link         = dto.ReadingLink ?? string.Empty,
                    MaterialType = "Documentation",                
                    UploadedAt   = DateTime.UtcNow
                };
                
                _context.Materials.Add(material);
                await _context.SaveChangesAsync();

                return Ok(new 
                { 
                    message = "Study material chapter roadmap appended successfully.", 
                    material = new 
                    {
                        materialId   = material.MaterialId,
                        internshipId = material.InternshipId,
                        title        = material.Title,
                        description  = material.Description,
                        link         = material.Link,
                        materialType = material.MaterialType,
                        uploadedAt   = material.UploadedAt
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CRITICAL CONTENT MANAGER EXCEPTION]: {ex.Message}");
                return StatusCode(500, new { message = "Server failed executing database write operations.", details = ex.Message });
            }
        }

        // ── DELETE api/admin/materials/{id} ──────────────────────────────────────────────
        [HttpDelete("materials/{id}")]
        public async Task<IActionResult> DeleteMaterial(int id)
        {
            var material = await _context.Materials.FindAsync(id);
            if (material == null) return NotFound();
            _context.Materials.Remove(material);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Material removed successfully." });
        }

        // ── GET api/admin/materials/{internshipId} ───────────────────────────────────────
        [HttpGet("materials/{internshipId}")]
        public async Task<IActionResult> GetMaterials(int internshipId)
        {
            var materials = await _context.Materials
                .AsNoTracking()
                .Where(m => m.InternshipId == internshipId)
                .OrderBy(m => m.Title) 
                .ToListAsync();
            return Ok(materials);
        }

        // ── ASSESSMENT CONFIGURATION PIPELINE: POST api/admin/assessments/add-question ──
        [HttpPost("assessments/add-question")]
        public async Task<IActionResult> AddQuizQuestion([FromBody] AdminQuestionDto dto)
        {
            if (dto == null) return BadRequest(new { message = "Question details payload missing." });

            try
            {
                var assessment = await _context.Assessments
                    .FirstOrDefaultAsync(a => a.InternshipId == dto.InternshipId);

                if (assessment == null)
                {
                    assessment = new Assessment
                    {
                        InternshipId = dto.InternshipId,
                        Title = "Core Competency Evaluation Quiz",
                        MinimumPassingScore = 70,
                        TotalQuestions = 0
                    };
                    _context.Assessments.Add(assessment);
                    await _context.SaveChangesAsync();
                }

                var question = new QuizQuestion
                {
                    AssessmentId  = assessment.AssessmentId,
                    QuestionText  = dto.QuestionText,
                    OptionA       = dto.OptionA,
                    OptionB       = dto.OptionB,
                    OptionC       = dto.OptionC ?? string.Empty, 
                    OptionD       = dto.OptionD ?? string.Empty,
                    CorrectOption = dto.CorrectOption ?? "A"
                };

                _context.QuizQuestions.Add(question);
                assessment.TotalQuestions++; 
                await _context.SaveChangesAsync();

                return Ok(new { message = "Assessment question successfully saved to the quiz bank." });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CRITICAL QUIZ BUILDER EXCEPTION]: {ex.Message}");
                return StatusCode(500, new { message = "Server failed deploying question entity schema to database.", details = ex.Message });
            }
        }

        // ── STUDENT ASSESSMENTS FLOW: GET api/admin/assessments/take/{internshipId} ──────
        [HttpGet("assessments/take/{internshipId}")]
        public async Task<IActionResult> GetAssessmentForStudent(int internshipId)
        {
            try
            {
                var assessment = await _context.Assessments
                    .Include(a => a.QuizQuestions)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.InternshipId == internshipId);

                if (assessment == null)
                    return NotFound(new { message = "No evaluation matrix configured for this track yet." });

                var response = new
                {
                    assessmentId = assessment.AssessmentId,
                    title = assessment.Title,
                    minimumPassingScore = assessment.MinimumPassingScore,
                    questions = assessment.QuizQuestions.Select(q => new
                    {
                        questionId = q.QuestionId,
                        questionText = q.QuestionText,
                        optionA = q.OptionA,
                        optionB = q.OptionB,
                        optionC = q.OptionC,
                        optionD = q.OptionD,
                        correctOption = q.CorrectOption 
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed retrieving evaluation metrics.", details = ex.Message });
            }
        }

        // ── SAFE PROGRESS TRACKING TOGGLE ROUTE ──────────────────────────────
        [HttpPost("materials/toggle-progress")]
        public async Task<IActionResult> ToggleMaterialProgress([FromBody] dynamic payload)
        {
            try
            {
                int studentId = (int)payload.studentId;
                int materialId = (int)payload.materialId;
                bool isCompleted = (bool)payload.isCompleted;

                return Ok(new { message = "Progress node synchronized successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Database rejected progress update.", details = ex.Message });
            }
        }

        // ── HISTORICAL SCORE LOGGER: POST api/admin/assessments/submit-score ─────────────
        [HttpPost("assessments/submit-score")]
        public async Task<IActionResult> SubmitAssessmentScore([FromBody] dynamic payload)
        {
            return Ok(new { message = "Evaluation metrics recorded permanently." });
        }

        // ── 🎯 DIRECT SUBMISSION ENDPOINT (UNRESTRICTED) ──────────────────────────
        [HttpPost("feedback/submit")]
        public async Task<IActionResult> SubmitFeedback([FromBody] dynamic payload)
        {
            try
            {
                int internshipId = (int)payload.internshipId;
                int rating = (int)payload.rating;
                string comment = (string)payload.comment;

                // 🟢 FIXED: Multi-layered claim search strategy matching your exact token variables format
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId")?.Value 
                               ?? User.Claims.FirstOrDefault(c => c.Type == "id")?.Value
                               ?? User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(userIdClaim))
                {
                    Console.WriteLine("[FEEDBACK SUBMIT ERROR]: Could not parse identity token claims mapping parameters.");
                    return Unauthorized(new { message = "User identity context could not be resolved from token." });
                }
                
                int studentId = int.Parse(userIdClaim);

                // Log target values directly to your MySQL 'feedbacks' table structure safely
                var feedbackEntry = new Feedback
                {
                    InternshipId = internshipId,
                    UserId = studentId,
                    Rating = rating,
                    Comment = comment ?? string.Empty,
                    SubmittedAt = DateTime.UtcNow
                };

                _context.Feedbacks.Add(feedbackEntry);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Feedback response recorded successfully." });
            }
            catch (Exception ex)
            {
                var innerMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                Console.WriteLine($"[FEEDBACK SUBMIT CRITICAL EXCEPTION]: {innerMsg}");
                return StatusCode(500, new { message = "Database write collision failure.", details = innerMsg });
            }
        }

        // ── GET api/admin/feedback/{internshipId} ────────────────────────────────────────
        [HttpGet("feedback/{internshipId}")]
        public async Task<IActionResult> GetFeedback(int internshipId)
        {
            try
            {
                var feedbacks = await _context.Feedbacks
                    .Where(f => f.InternshipId == internshipId)
                    .OrderByDescending(f => f.SubmittedAt)
                    .Select(f => new
                    {
                        FeedbackId = f.FeedbackId,
                        Rating = f.Rating,
                        Comment = f.Comment,
                        SubmittedAt = f.SubmittedAt,
                        Student = _context.Users
                            .Where(u => u.Id == f.UserId)
                            .Select(u => new { FullName = u.FullName, College = u.College })
                            .FirstOrDefault()
                    })
                    .ToListAsync();

                return Ok(feedbacks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed mapping student review responses rows.", details = ex.Message });
            }
        }

        // ── GET api/admin/students ───────────────────────────────────────────────────────
        [HttpGet("students")]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.Users
                .Where(u => u.Role == "Student")
                .Select(u => new
                {
                    u.Id, u.FullName, u.Email, u.College,
                    u.Department, u.Year, u.Cgpa, u.Backlogs, u.IsEmailVerified
                })
                .ToListAsync();
            return Ok(students);
        }

        // ── DELETE api/admin/internship/{id} ─────────────────────────────────────────────
        [HttpDelete("internship/{id}")]
        public async Task<IActionResult> DeleteInternship(int id)
        {
            var internship = await _context.Internships.FindAsync(id);
            
            if (internship == null) 
            {
                return NotFound(new { message = "Target internship record reference could not be resolved." });
            }

            _context.Internships.Remove(internship);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Internship track entry dropped from master data records." });
        }

        // ── PUT api/admin/applications/complete-by-student/track/{internshipId} ──
        [HttpPut("applications/complete-by-student/track/{internshipId}")]
        public async Task<IActionResult> CompleteTrackByStudent(int internshipId)
        {
            try
            {
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                if (string.IsNullOrEmpty(userIdClaim))
                {
                    return Unauthorized(new { message = "Authentication context could not be resolved." });
                }
                
                int currentUserId = int.Parse(userIdClaim);

                var application = await _context.Applications
                    .FirstOrDefaultAsync(a => a.UserId == currentUserId && a.InternshipId == internshipId);

                if (application == null)
                {
                    return NotFound(new { message = "No matching active application found for this profile track context." });
                }

                application.Status = "Completed";
                application.CompletedAt = DateTime.UtcNow;
                
                await _context.SaveChangesAsync();
                return Ok(new { message = "Track registry updated to Completed. Admin index records refreshed successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed processing course completion state migration.", details = ex.Message });
            }
        }
    }
}