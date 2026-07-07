using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using learnappapi.Data;
using learnappapi.Models;
using learnappapi.Services;
using learnappapi.DTOs;

namespace learnappapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly EmailService _emailService;

        public AuthController(ApplicationDbContext context, IConfiguration config, EmailService emailService)
        {
            _context = context;
            _config = config;
            _emailService = emailService;
        }

        // POST api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "An account with this email already exists." });

            // Determine if SMTP is configured — if not, auto-verify so registration still works
            bool smtpConfigured = !string.IsNullOrWhiteSpace(_config["Smtp:Username"])
                                   && _config["Smtp:Username"] != "YOUR_MAILTRAP_USERNAME";

            var user = new User
            {
                FullName        = dto.FullName,
                Email           = dto.Email,
                PasswordHash    = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role            = "Student",
                Cgpa            = dto.Cgpa,
                Backlogs        = dto.Backlogs,
                College         = dto.College,
                Department      = dto.Department,
                Year            = dto.Year,
                // Auto-verify when SMTP is not configured so users can log in immediately
                IsEmailVerified = !smtpConfigured
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            if (smtpConfigured)
            {
                // Generate and save OTP, send email
                await SendNewOtp(dto.Email, dto.FullName);
                return Ok(new { message = "Registration successful! Check your email for the verification OTP.", requiresOtp = true });
            }
            else
            {
                // SMTP not configured — auto-verified, redirect straight to login
                return Ok(new { message = "Registration successful! You can now log in.", requiresOtp = false });
            }
        }

        // POST api/auth/verify-otp
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var otpRecord = await _context.EmailOtps
                .Where(o => o.Email == dto.Email && o.OtpCode == dto.OtpCode && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (otpRecord == null)
                return BadRequest(new { message = "Invalid OTP code. Please try again." });

            if (otpRecord.ExpiresAt < DateTime.UtcNow)
                return BadRequest(new { message = "OTP has expired. Please request a new one." });

            otpRecord.IsUsed = true;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user != null)
                user.IsEmailVerified = true;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Email verified successfully! You can now log in." });
        }

        // POST api/auth/resend-otp
        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp([FromBody] ResendOtpDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                return NotFound(new { message = "No account found with this email." });

            if (user.IsEmailVerified)
                return BadRequest(new { message = "This email is already verified." });

            await SendNewOtp(dto.Email, user.FullName);
            return Ok(new { message = "A new OTP has been sent to your email." });
        }

        // POST api/auth/send-otp
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpDto dto)
        {
            // You may want to check if the user exists or other business logic here
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new { message = "Email and Name are required." });

            // Generate a random OTP (6 digits)
            var otp = new Random().Next(100000, 999999).ToString();

            // Save OTP to database (EmailOtps table)
            var otpRecord = new EmailOtp
            {
                Email = dto.Email,
                OtpCode = otp,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            };
            _context.EmailOtps.Add(otpRecord);
            await _context.SaveChangesAsync();

            // Send OTP email
            await _emailService.SendOtpEmailAsync(dto.Email, dto.Name, otp);

            return Ok(new { message = "OTP sent successfully!" });
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            if (!user.IsEmailVerified)
                return Unauthorized(new
                {
                    message    = "Please verify your email before logging in.",
                    requiresOtp = true,
                    email      = dto.Email
                });

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                role   = user.Role,
                userId = user.Id,
                name   = user.FullName,
                email  = user.Email
            });
        }

        // ── Private helpers ───────────────────────────────────────────────
        private async Task SendNewOtp(string email, string name)
        {
            var otp = new Random().Next(100000, 999999).ToString();
            _context.EmailOtps.Add(new EmailOtp
            {
                Email     = email,
                OtpCode   = otp,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed    = false
            });
            await _context.SaveChangesAsync();

            // Fire-and-forget — email failure won't break registration
            _ = _emailService.SendOtpEmailAsync(email, name, otp);
        }

        private string GenerateJwtToken(User user)
        {
            var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email,          user.Email),
                new Claim(ClaimTypes.Role,           user.Role),
                new Claim(ClaimTypes.Name,           user.FullName)
            };

            var token = new JwtSecurityToken(
                issuer:            _config["Jwt:Issuer"],
                audience:          _config["Jwt:Audience"],
                claims:            claims,
                expires:           DateTime.UtcNow.AddHours(double.Parse(_config["Jwt:ExpiryHours"]!)),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}