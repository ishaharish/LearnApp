namespace learnappapi.DTOs
{
    public class RegisterDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string College { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Year { get; set; } = 1;
        public decimal Cgpa { get; set; }
        public int Backlogs { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class VerifyOtpDto
    {
        public string Email { get; set; } = string.Empty;
        public string OtpCode { get; set; } = string.Empty;
    }

    public class ResendOtpDto
    {
        public string Email { get; set; } = string.Empty;
    }

    public class CreateInternshipDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Location { get; set; } = "Remote";
        public decimal MinCgpa { get; set; }
        public int MaxBacklogs { get; set; }
        public int MaxSlots { get; set; } = 10;
        public DateTime Deadline { get; set; }
    }

    public class UpdateInternshipDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Location { get; set; } = "Remote";
        public decimal MinCgpa { get; set; }
        public int MaxBacklogs { get; set; }
        public int MaxSlots { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateProfileDto
    {
        public string FullName { get; set; } = string.Empty;
        public string College { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Cgpa { get; set; }
        public int Backlogs { get; set; }
    }

    public class CreateMaterialDto
    {
        public int InternshipId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string MaterialType { get; set; } = "Link";
    }

    public class CreateFeedbackDto
    {
        public int InternshipId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }

}
